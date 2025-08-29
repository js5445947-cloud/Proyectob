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
    public class PromocionesController : ControllerBase
    {
        private readonly BdContext _db;
        public PromocionesController(BdContext db) { _db = db; }

        // GET: api/promociones
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PromocionReadDto>>> List()
        {
            var list = await _db.Promociones
                .OrderByDescending(p => p.FechaInicio)
                .Select(p => new PromocionReadDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descuento = p.Descuento,
                    FechaInicio = p.FechaInicio,
                    FechaFin = p.FechaFin,
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.ProductoId == null ? null : p.Producto!.Nombre
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/promociones/vigentes?fecha=2025-08-27
        [HttpGet("vigentes")]
        public async Task<ActionResult<IEnumerable<PromocionReadDto>>> Vigentes([FromQuery] DateTime? fecha)
        {
            var f = (fecha ?? DateTime.UtcNow);
            var list = await _db.Promociones
                .Where(p => p.FechaInicio <= f && p.FechaFin >= f)
                .Select(p => new PromocionReadDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descuento = p.Descuento,
                    FechaInicio = p.FechaInicio,
                    FechaFin = p.FechaFin,
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.ProductoId == null ? null : p.Producto!.Nombre
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/promociones/by-producto/5
        [HttpGet("by-producto/{productoId:int}")]
        public async Task<ActionResult<IEnumerable<PromocionReadDto>>> ByProducto(int productoId)
        {
            var list = await _db.Promociones
                .Where(p => p.ProductoId == productoId)
                .Select(p => new PromocionReadDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descuento = p.Descuento,
                    FechaInicio = p.FechaInicio,
                    FechaFin = p.FechaFin,
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.Producto!.Nombre
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/promociones/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<PromocionReadDto>> GetById(int id)
        {
            var dto = await _db.Promociones
                .Where(p => p.Id == id)
                .Select(p => new PromocionReadDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descuento = p.Descuento,
                    FechaInicio = p.FechaInicio,
                    FechaFin = p.FechaFin,
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.ProductoId == null ? null : p.Producto!.Nombre
                })
                .FirstOrDefaultAsync();

            if (dto is null) return NotFound();
            return Ok(dto);
        }

        // POST: api/promociones
        [HttpPost]
        public async Task<ActionResult<PromocionReadDto>> Create([FromBody] PromocionCreateDto dto)
        {
            if (dto is null) return BadRequest("Body requerido.");
            if (string.IsNullOrWhiteSpace(dto.Nombre)) return BadRequest("Nombre es requerido.");
            if (dto.Descuento <= 0 || dto.Descuento >= 1) return BadRequest("Descuento debe estar entre 0 y 1 (ej. 0.15).");
            if (dto.FechaFin < dto.FechaInicio) return BadRequest("FechaFin no puede ser menor que FechaInicio.");

            if (dto.ProductoId.HasValue)
            {
                var exists = await _db.Productos.AnyAsync(p => p.Id == dto.ProductoId.Value);
                if (!exists) return BadRequest($"ProductoId {dto.ProductoId} no existe.");
            }

            var entity = new Promocion
            {
                Nombre = dto.Nombre,
                Descuento = dto.Descuento,
                FechaInicio = dto.FechaInicio,
                FechaFin = dto.FechaFin,
                ProductoId = dto.ProductoId
            };

            _db.Promociones.Add(entity);
            await _db.SaveChangesAsync();

            // proyección a read dto
            var created = await _db.Promociones
                .Where(p => p.Id == entity.Id)
                .Select(p => new PromocionReadDto
                {
                    Id = p.Id,
                    Nombre = p.Nombre,
                    Descuento = p.Descuento,
                    FechaInicio = p.FechaInicio,
                    FechaFin = p.FechaFin,
                    ProductoId = p.ProductoId,
                    ProductoNombre = p.ProductoId == null ? null : p.Producto!.Nombre
                })
                .FirstAsync();

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        // PUT: api/promociones/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] PromocionCreateDto dto)
        {
            var entity = await _db.Promociones.FindAsync(id);
            if (entity is null) return NotFound();

            if (string.IsNullOrWhiteSpace(dto.Nombre)) return BadRequest("Nombre es requerido.");
            if (dto.Descuento <= 0 || dto.Descuento >= 1) return BadRequest("Descuento debe estar entre 0 y 1.");
            if (dto.FechaFin < dto.FechaInicio) return BadRequest("FechaFin no puede ser menor que FechaInicio.");
            if (dto.ProductoId.HasValue)
            {
                var exists = await _db.Productos.AnyAsync(p => p.Id == dto.ProductoId.Value);
                if (!exists) return BadRequest($"ProductoId {dto.ProductoId} no existe.");
            }

            entity.Nombre = dto.Nombre;
            entity.Descuento = dto.Descuento;
            entity.FechaInicio = dto.FechaInicio;
            entity.FechaFin = dto.FechaFin;
            entity.ProductoId = dto.ProductoId;

            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/promociones/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Promociones.FindAsync(id);
            if (entity is null) return NotFound();

            _db.Promociones.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
