using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProveedoresController : ControllerBase
    {
        private readonly BdContext _db;
        public ProveedoresController(BdContext db) { _db = db; }

        // GET: api/proveedores
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Proveedor>>> GetAll()
        {
            var list = await _db.Proveedores.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // GET: api/proveedores/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Proveedor>> GetById(int id)
        {
            var entity = await _db.Proveedores.FindAsync(id);
            if (entity is null) return NotFound();
            return Ok(entity);
        }

        // GET: api/proveedores/by-documento/123456
        [HttpGet("by-documento/{documento}")]
        public async Task<ActionResult<Proveedor>> GetByDocumento(string documento)
        {
            var entity = await _db.Proveedores.AsNoTracking()
                .FirstOrDefaultAsync(p => p.Documento == documento);
            if (entity is null) return NotFound();
            return Ok(entity);
        }

        // POST: api/proveedores
        [HttpPost]
        public async Task<ActionResult<Proveedor>> Create([FromBody] Proveedor request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(request.Documento))
                return BadRequest("Documento es requerido.");

            var exists = await _db.Proveedores.AnyAsync(p => p.Documento == request.Documento);
            if (exists) return Conflict("Ya existe un proveedor con ese documento.");

            _db.Proveedores.Add(request);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        // PUT: api/proveedores/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Proveedor request)
        {
            if (id != request.Id) return BadRequest("Id de la URL no coincide con el del cuerpo.");

            var original = await _db.Proveedores.FindAsync(id);
            if (original is null) return NotFound();

            if (original.Documento != request.Documento)
            {
                var docTaken = await _db.Proveedores.AnyAsync(p => p.Documento == request.Documento);
                if (docTaken) return Conflict("Ya existe un proveedor con ese documento.");
            }

            _db.Entry(original).CurrentValues.SetValues(request);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/proveedores/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Proveedores.FindAsync(id);
            if (entity is null) return NotFound();

            _db.Proveedores.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
