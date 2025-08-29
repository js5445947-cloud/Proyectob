using Domain.Entities;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientesController : ControllerBase
    {
        private readonly BdContext _db;
        public ClientesController(BdContext db) { _db = db; }

        // GET: api/clientes
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cliente>>> GetAll()
        {
            var list = await _db.Clientes.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // GET: api/clientes/5
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Cliente>> GetById(int id)
        {
            var entity = await _db.Clientes.FindAsync(id);
            if (entity is null) return NotFound();
            return Ok(entity);
        }

        // GET: api/clientes/by-documento/123456
        [HttpGet("by-documento/{documento}")]
        public async Task<ActionResult<Cliente>> GetByDocumento(string documento)
        {
            var entity = await _db.Clientes.AsNoTracking()
                .FirstOrDefaultAsync(c => c.Documento == documento);
            if (entity is null) return NotFound();
            return Ok(entity);
        }

        // POST: api/clientes
        [HttpPost]
        public async Task<ActionResult<Cliente>> Create([FromBody] Cliente request)
        {
            if (string.IsNullOrWhiteSpace(request.Nombre))
                return BadRequest("Nombre es requerido.");
            if (string.IsNullOrWhiteSpace(request.Documento))
                return BadRequest("Documento es requerido.");

            // Validar duplicado de documento
            var exists = await _db.Clientes.AnyAsync(c => c.Documento == request.Documento);
            if (exists) return Conflict("Ya existe un cliente con ese documento.");

            _db.Clientes.Add(request);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = request.Id }, request);
        }

        // PUT: api/clientes/5
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] Cliente request)
        {
            if (id != request.Id) return BadRequest("Id de la URL no coincide con el del cuerpo.");

            // Validar existencia
            var original = await _db.Clientes.FindAsync(id);
            if (original is null) return NotFound();

            // Validar documento único (si cambia)
            if (original.Documento != request.Documento)
            {
                var docTaken = await _db.Clientes.AnyAsync(c => c.Documento == request.Documento);
                if (docTaken) return Conflict("Ya existe un cliente con ese documento.");
            }

            _db.Entry(original).CurrentValues.SetValues(request);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        // DELETE: api/clientes/5
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var entity = await _db.Clientes.FindAsync(id);
            if (entity is null) return NotFound();

            _db.Clientes.Remove(entity);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
