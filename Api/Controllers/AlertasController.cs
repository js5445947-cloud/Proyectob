using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Aplication.DTOs;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AlertasController : ControllerBase
    {
        private readonly BdContext _db;
        public AlertasController(BdContext db) { _db = db; }

        // GET: api/alertas
        [HttpGet]
        public async Task<ActionResult<IEnumerable<AlertaReadDto>>> List([FromQuery] DateTime? desde, [FromQuery] DateTime? hasta)
        {
            var q = _db.AlertasStock.AsQueryable();
            if (desde.HasValue) q = q.Where(a => a.Fecha >= desde.Value);
            if (hasta.HasValue) q = q.Where(a => a.Fecha < hasta.Value.AddDays(1));

            var list = await q
                .OrderByDescending(a => a.Fecha)
                .Select(a => new AlertaReadDto
                {
                    Id = a.Id,
                    Fecha = a.Fecha,
                    ProductoId = a.ProductoId,
                    ProductoNombre = a.Producto.Nombre,
                    Mensaje = a.Mensaje
                })
                .ToListAsync();

            return Ok(list);
        }

        // GET: api/alertas/by-producto/5
        [HttpGet("by-producto/{productoId:int}")]
        public async Task<ActionResult<IEnumerable<AlertaReadDto>>> ByProducto(int productoId)
        {
            var list = await _db.AlertasStock
                .Where(a => a.ProductoId == productoId)
                .OrderByDescending(a => a.Fecha)
                .Select(a => new AlertaReadDto
                {
                    Id = a.Id,
                    Fecha = a.Fecha,
                    ProductoId = a.ProductoId,
                    ProductoNombre = a.Producto.Nombre,
                    Mensaje = a.Mensaje
                })
                .ToListAsync();

            return Ok(list);
        }
    }
}
