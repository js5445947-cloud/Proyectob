using System.Collections.Generic;
using System.Threading.Tasks;
using Aplication.DTOs;
using Application.UseCases.Productos;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ProductoReadDto>>> GetAll(
            [FromServices] IListarProductos listar,
            [FromQuery] string? texto)
        {
            var list = await listar.Handle(texto, soloActivos: true);
            return Ok(list);
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ProductoReadDto>> GetById(
            int id,
            [FromServices] IGetProductoById getById)
        {
            var dto = await getById.Handle(id);
            if (dto is null) return NotFound();
            return Ok(dto);
        }

        [HttpPost]
        public async Task<ActionResult<ProductoReadDto>> Create(
            [FromBody] ProductoCreateDto request,
            [FromServices] ICrearProducto crear)
        {
            var created = await crear.Handle(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(
            int id,
            [FromBody] ProductoUpdateDto request,
            [FromServices] IActualizarProducto actualizar)
        {
            if (id != request.Id) return BadRequest("Id de la URL no coincide con el del cuerpo.");
            await actualizar.Handle(request);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(
            int id,
            [FromServices] IEliminarProducto eliminar)
        {
            await eliminar.Handle(id);
            return NoContent();
        }

        [HttpPatch("{id:int}/activar")]
        public async Task<IActionResult> Activar(
            int id,
            [FromServices] IActivarProducto activar)
        {
            await activar.Handle(id);
            return NoContent();
        }

        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<ProductoReadDto>>> Search(
            [FromQuery] string texto,
            [FromServices] IListarProductos listar)
        {
            var list = await listar.Handle(texto, soloActivos: true);
            return Ok(list);
        }

        [HttpGet("low-stock")]
        public async Task<ActionResult<IEnumerable<ProductoReadDto>>> GetLowStock(
            [FromServices] IListarProductos listar)
        {
            // Podrías crear un caso de uso específico; aquí reuso y filtro en memoria por simpleza:
            var list = await listar.Handle(null, soloActivos: true);
            return Ok(list.Where(p => p.Stock <= p.StockMinimo));
        }
    }
}
