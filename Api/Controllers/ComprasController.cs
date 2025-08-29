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
    public class ComprasController : ControllerBase
    {
        private readonly BdContext _db;
        public ComprasController(BdContext db) { _db = db; }

        // GET: api/compras/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<CompraReadDto>> GetById(int id)
        {
            var dto = await _db.Compras
                .Where(c => c.Id == id)
                .Select(c => new CompraReadDto
                {
                    Id = c.Id,
                    Fecha = c.Fecha,
                    Total = c.Total,
                    ProveedorId = c.ProveedorId,
                    ProveedorNombre = c.Proveedor.Nombre,
                    Detalles = c.Detalles.Select(d => new CompraDetalleDto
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

        // GET: api/compras?desde=2025-08-01&hasta=2025-08-31
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompraReadDto>>> List([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var q = _db.Compras.AsQueryable();
            if (desde.HasValue) q = q.Where(c => c.Fecha >= desde.Value);
            if (hasta.HasValue) q = q.Where(c => c.Fecha < hasta.Value.AddDays(1));

            var list = await q
                .OrderByDescending(c => c.Fecha)
                .Select(c => new CompraReadDto
                {
                    Id = c.Id,
                    Fecha = c.Fecha,
                    Total = c.Total,
                    ProveedorId = c.ProveedorId,
                    ProveedorNombre = c.Proveedor.Nombre,
                    Detalles = new List<CompraDetalleDto>() // lista liviana (sin detalles)
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/compras
        [HttpPost]
        public async Task<ActionResult<CompraReadDto>> Create([FromBody] CompraCreateDto dto)
        {
            if (dto is null) return BadRequest("Body requerido.");
            if (dto.Items is null || dto.Items.Count == 0) return BadRequest("La compra debe tener al menos un ítem.");
            if (dto.Items.Any(i => i.Cantidad <= 0 || i.PrecioUnitario <= 0))
                return BadRequest("Todas las cantidades y precios deben ser > 0.");

            // Validar proveedor para evitar FK 500
            var proveedorExists = await _db.Proveedores.AnyAsync(p => p.Id == dto.ProveedorId);
            if (!proveedorExists) return BadRequest($"ProveedorId {dto.ProveedorId} no existe.");

            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                // Cargar productos involucrados
                var productoIds = dto.Items.Select(i => i.ProductoId).Distinct().ToList();
                var productos = await _db.Productos
                    .Where(p => productoIds.Contains(p.Id))
                    .ToDictionaryAsync(p => p.Id);

                // Validar existencia de productos
                foreach (var item in dto.Items)
                {
                    if (!productos.ContainsKey(item.ProductoId))
                        return BadRequest($"Producto {item.ProductoId} no existe.");
                }

                // Crear cabecera
                var compra = new Compra
                {
                    ProveedorId = dto.ProveedorId,
                    Fecha = dto.Fecha?.ToUniversalTime() ?? DateTime.UtcNow,
                    Total = 0m
                };

                _db.Compras.Add(compra);
                await _db.SaveChangesAsync();

                // Crear detalles y actualizar stock (suma)
                decimal total = 0m;
                foreach (var item in dto.Items)
                {
                    var prod = productos[item.ProductoId];

                    var det = new DetalleCompra
                    {
                        CompraId = compra.Id,
                        ProductoId = item.ProductoId,
                        Cantidad = item.Cantidad,
                        PrecioUnitario = item.PrecioUnitario
                    };
                    _db.DetallesCompra.Add(det);

                    // Suma stock
                    prod.Stock += item.Cantidad;
                    _db.Productos.Update(prod);

                    total += (item.PrecioUnitario * item.Cantidad);
                }

                compra.Total = total;
                _db.Compras.Update(compra);

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                // PROYECCIÓN: devolver como DTO (sin ciclos)
                var createdDto = await _db.Compras
                    .Where(c => c.Id == compra.Id)
                    .Select(c => new CompraReadDto
                    {
                        Id = c.Id,
                        Fecha = c.Fecha,
                        Total = c.Total,
                        ProveedorId = c.ProveedorId,
                        ProveedorNombre = c.Proveedor.Nombre,
                        Detalles = c.Detalles.Select(d => new CompraDetalleDto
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
                return Problem($"Error de base de datos al registrar la compra. Detalle: {dbex.InnerException?.Message ?? dbex.Message}");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Problem($"Error al registrar la compra: {ex.Message}");
            }
        }
    }
}
