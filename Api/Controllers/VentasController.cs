using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplication.DTOs;            // <- tus DTOs (Create y Read)
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VentasController : ControllerBase
    {
        private readonly BdContext _db;
        public VentasController(BdContext db) { _db = db; }

        // GET: api/ventas/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<VentaReadDto>> GetById(int id)
        {
            var dto = await _db.Ventas
                .Where(v => v.Id == id)
                .Select(v => new VentaReadDto
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    ClienteId = v.ClienteId,
                    ClienteNombre = v.Cliente.Nombre,
                    Detalles = v.Detalles.Select(d => new VentaDetalleDto
                    {
                        ProductoId = d.ProductoId,
                        ProductoNombre = d.Producto.Nombre,
                        Cantidad = d.Cantidad,
                        PrecioUnitario = d.PrecioUnitario
                    }).ToList()
                })
                .FirstOrDefaultAsync();

            if (dto is null) return NotFound();
            return Ok(dto);
        }

        // GET: api/ventas?desde=2025-08-01&hasta=2025-08-31
        [HttpGet]
        public async Task<ActionResult<IEnumerable<VentaReadDto>>> List([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var q = _db.Ventas.AsQueryable();
            if (desde.HasValue) q = q.Where(v => v.Fecha >= desde.Value);
            if (hasta.HasValue) q = q.Where(v => v.Fecha < hasta.Value.AddDays(1));

            var list = await q
                .OrderByDescending(v => v.Fecha)
                .Select(v => new VentaReadDto
                {
                    Id = v.Id,
                    Fecha = v.Fecha,
                    Total = v.Total,
                    ClienteId = v.ClienteId,
                    ClienteNombre = v.Cliente.Nombre,
                    Detalles = new List<VentaDetalleDto>() // lista liviana (sin detalles)
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/ventas
        [HttpPost]
        public async Task<ActionResult<VentaReadDto>> Create([FromBody] VentaCreateDto dto)
        {
            if (dto is null) return BadRequest("Body requerido.");
            if (dto.Items is null || dto.Items.Count == 0) return BadRequest("La venta debe tener al menos un ítem.");
            if (dto.Items.Any(i => i.Cantidad <= 0)) return BadRequest("Todas las cantidades deben ser > 0.");

            // Validar cliente existente para evitar FK 500
            var clienteExists = await _db.Clientes.AnyAsync(c => c.Id == dto.ClienteId);
            if (!clienteExists) return BadRequest($"ClienteId {dto.ClienteId} no existe.");

            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                // Cargar productos involucrados
                var productoIds = dto.Items.Select(i => i.ProductoId).Distinct().ToList();
                var productos = await _db.Productos
                    .Where(p => productoIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                // Validaciones de existencia y stock
                foreach (var item in dto.Items)
                {
                    if (!productos.ContainsKey(item.ProductoId))
                        return BadRequest($"Producto {item.ProductoId} no existe.");

                    var prod = productos[item.ProductoId];

                    if (prod.Stock < item.Cantidad)
                        return BadRequest($"Stock insuficiente para '{prod.Nombre}'. Disponible: {prod.Stock}, solicitado: {item.Cantidad}.");
                }

                // Crear cabecera
                var venta = new Venta
                {
                    ClienteId = dto.ClienteId,
                    Fecha = dto.Fecha?.ToUniversalTime() ?? DateTime.UtcNow,
                    Total = 0m
                };

                _db.Ventas.Add(venta);
                await _db.SaveChangesAsync();

                // Crear detalles y actualizar stock
                decimal total = 0m;
                foreach (var item in dto.Items)
                {
                    var prod = productos[item.ProductoId];

                    var precioUnit = dto.UsarPrecioProducto
                        ? prod.Precio
                        : (item.PrecioUnitario ?? prod.Precio);

                    var det = new DetalleVenta
                    {
                        VentaId = venta.Id,
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = precioUnit
                    };
                    _db.DetallesVenta.Add(det);

                    // Resta stock
                    prod.Stock -= item.Cantidad;
                    _db.Productos.Update(prod);

                    total += (precioUnit * item.Cantidad);

                    // Alerta si stock bajo
                    if (prod.Stock <= prod.StockMinimo)
                    {
                        _db.AlertasStock.Add(new AlertaStock
                        {
                            Fecha = DateTime.UtcNow,
                            ProductoId = prod.Id,
                            Mensaje = $"Stock bajo de '{prod.Nombre}': {prod.Stock} (mínimo {prod.StockMinimo})."
                        });
                    }
                }

                // Actualizar total
                venta.Total = total;
                _db.Ventas.Update(venta);

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                // PROYECCIÓN: devolver como DTO (sin ciclos)
                var createdDto = await _db.Ventas
                    .Where(v => v.Id == venta.Id)
                    .Select(v => new VentaReadDto
                    {
                        Id = v.Id,
                        Fecha = v.Fecha,
                        Total = v.Total,
                        ClienteId = v.ClienteId,
                        ClienteNombre = v.Cliente.Nombre,
                        Detalles = v.Detalles.Select(d => new VentaDetalleDto
                        {
                            ProductoId = d.ProductoId,
                            ProductoNombre = d.Producto.Nombre,
                            Cantidad = d.Cantidad,
                            PrecioUnitario = d.PrecioUnitario
                        }).ToList()
                    })
                    .FirstAsync();

                return CreatedAtAction(nameof(GetById), new { id = createdDto.Id }, createdDto);
            }
            catch (DbUpdateException dbex)
            {
                await tx.RollbackAsync();
                return Problem($"Error de base de datos al registrar la venta. Detalle: {dbex.InnerException?.Message ?? dbex.Message}");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Problem($"Error al registrar la venta: {ex.Message}");
            }
        }
    }
}
