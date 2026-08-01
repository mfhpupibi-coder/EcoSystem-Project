using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EcoSystem.Data;
using EcoSystem.Data.Models;

namespace EcoSystem.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductosController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> Get()
        {
            return await _context.Productos.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> Post([FromBody] Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = producto.Id }, producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, [FromBody] Producto producto)
        {
            if (id != producto.Id) return BadRequest("El ID de la URL no coincide con el ID del objeto.");

            _context.Entry(producto).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!_context.Productos.Any(e => e.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent(); // 204 OK: Actualización Exitosa
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null) return NotFound($"No se encontró ningún producto con el ID {id}.");

            try
            {
                _context.Productos.Remove(producto);
                await _context.SaveChangesAsync();
                return NoContent(); // 204 OK: Eliminación Exitosa
            }
            catch (DbUpdateException ex)
            {
                // Captura si el registro no se puede borrar por estar relacionado con otra tabla en Supabase
                return BadRequest("No se puede eliminar el producto porque está siendo utilizado en otros registros.");
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error interno al intentar eliminar: {ex.Message}");
            }
        }
    }
}