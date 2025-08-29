using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplication.DTOs;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DevolucionesController : ControllerBase
    {
        private readonly BdContext _db;
        public DevolucionesController(BdContext db) { _db = db; }

        // GET: api/devoluciones/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<DevolucionReadDto>> GetById(int id)
        {
            var dto = await _db.Devoluciones
                .Where(d => d.Id == id)
                .Select(d => new DevolucionReadDto
                {
                    Id = d.Id,
                    Fecha = d.Fecha,
                    Motivo = d.Motivo,
                    VentaId = d.VentaId,
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.Producto.Nombre,
                    Cantidad = d.Cantidad     // si no agregaste la columna, cámbialo a 1
                })
                .FirstOrDefaultAsync();

            if (dto is null) return NotFound();
            return Ok(dto);
        }

        // GET: api/devoluciones/by-venta/5
        [HttpGet("by-venta/{ventaId:int}")]
        public async Task<ActionResult<IEnumerable<DevolucionReadDto>>> ListByVenta(int ventaId)
        {
            var list = await _db.Devoluciones
                .Where(d => d.VentaId == ventaId)
                .OrderByDescending(d => d.Fecha)
                .Select(d => new DevolucionReadDto
                {
                    Id = d.Id,
                    Fecha = d.Fecha,
                    Motivo = d.Motivo,
                    VentaId = d.VentaId,
                    ProductoId = d.ProductoId,
                    ProductoNombre = d.Producto.Nombre,
                    Cantidad = d.Cantidad // o 1 si no tienes columna
                })
                .ToListAsync();

            return Ok(list);
        }

        // POST: api/devoluciones
        [HttpPost]
        public async Task<ActionResult<DevolucionReadDto>> Create([FromBody] DevolucionCreateDto dto)
        {
            if (dto is null) return BadRequest("Body requerido.");
            if (string.IsNullOrWhiteSpace(dto.Motivo)) return BadRequest("Motivo es requerido.");
            if (dto.Cantidad <= 0) return BadRequest("Cantidad debe ser > 0.");

            await using var tx = await _db.Database.BeginTransactionAsync();
            try
            {
                // 1) Validar venta
                var venta = await _db.Ventas
                    .Include(v => v.Detalles)
                    .FirstOrDefaultAsync(v => v.Id == dto.VentaId);
                if (venta is null) return BadRequest($"VentaId {dto.VentaId} no existe.");

                // 2) Validar que el producto esté en los detalles de la venta
                var detalle = venta.Detalles.FirstOrDefault(d => d.ProductoId == dto.ProductoId);
                if (detalle is null) return BadRequest($"El producto {dto.ProductoId} no pertenece a la venta {dto.VentaId}.");

                // 3) Validar que no exceda lo vendido menos lo ya devuelto
                var yaDevuelto = await _db.Devoluciones
                    .Where(d => d.VentaId == dto.VentaId && d.ProductoId == dto.ProductoId)
                    .SumAsync(d => (int?)d.Cantidad ?? 0); // si no tienes Cantidad, reemplaza por 0/1 según tu caso

                var disponibleParaDevolver = detalle.Cantidad - yaDevuelto;
                if (dto.Cantidad > disponibleParaDevolver)
                    return BadRequest($"No se puede devolver {dto.Cantidad}. Ya devuelto: {yaDevuelto}. Vendido: {detalle.Cantidad}. Disponible: {disponibleParaDevolver}.");

                // 4) Actualizar stock (suma lo devuelto)
                var producto = await _db.Productos.FirstOrDefaultAsync(p => p.Id == dto.ProductoId);
                if (producto is null) return BadRequest($"ProductoId {dto.ProductoId} no existe."); // seguridad

                producto.Stock += dto.Cantidad;  // si no tienes Cantidad en DB, usa +1
                _db.Productos.Update(producto);

                // 5) Registrar devolución
                var devolucion = new Devolucion
                {
                    VentaId = dto.VentaId,
                    ProductoId = dto.ProductoId,
                    Motivo = dto.Motivo,
                    Fecha = dto.Fecha?.ToUniversalTime() ?? DateTime.UtcNow,
                    Cantidad = dto.Cantidad     // si no tienes columna, quita esta línea
                };

                _db.Devoluciones.Add(devolucion);

                await _db.SaveChangesAsync();
                await tx.CommitAsync();

                // 6) Proyección a DTO de salida
                var createdDto = await _db.Devoluciones
                    .Where(d => d.Id == devolucion.Id)
                    .Select(d => new DevolucionReadDto
                    {
                        Id = d.Id,
                        Fecha = d.Fecha,
                        Motivo = d.Motivo,
                        VentaId = d.VentaId,
                        ProductoId = d.ProductoId,
                        ProductoNombre = d.Producto.Nombre,
                        Cantidad = d.Cantidad // o 1 si no tienes columna
                    })
                    .FirstAsync();

                return CreatedAtAction(nameof(GetById), new { id = createdDto.Id }, createdDto);
            }
            catch (DbUpdateException dbex)
            {
                await tx.RollbackAsync();
                return Problem($"Error de base de datos al registrar la devolución. Detalle: {dbex.InnerException?.Message ?? dbex.Message}");
            }
            catch (Exception ex)
            {
                await tx.RollbackAsync();
                return Problem($"Error al registrar la devolución: {ex.Message}");
            }
        }
    }
}
