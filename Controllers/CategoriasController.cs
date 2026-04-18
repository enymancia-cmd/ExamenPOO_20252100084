using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenPOO_20252100084.Data;
using ExamenPOO_20252100084.Models;

namespace ExamenPOO_20252100084.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriasController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CategoriasController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var categorias = await _context.Categorias.ToListAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categoria = await _context.Categorias.FindAsync(id);

            if (categoria == null)
                return NotFound("Categoría no encontrada");

            return Ok(categoria);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Categoria categoria)
        {
            if (string.IsNullOrWhiteSpace(categoria.Nombre) || categoria.Nombre.Length > 100)
                return BadRequest("Nombre inválido");

            _context.Categorias.Add(categoria);
            await _context.SaveChangesAsync();

            return Ok(categoria);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Categoria categoria)
        {
            var cat = await _context.Categorias.FindAsync(id);

            if (cat == null)
                return NotFound("Categoría no encontrada");

            cat.Nombre = categoria.Nombre;
            cat.Descripcion = categoria.Descripcion;

            await _context.SaveChangesAsync();

            return Ok(cat);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var categoria = await _context.Categorias
                .Include(c => c.Productos)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (categoria == null)
                return NotFound("Categoría no encontrada");

            if (categoria.Productos != null && categoria.Productos.Count > 0)
                return Conflict("No se puede eliminar, tiene productos asociados");

            _context.Categorias.Remove(categoria);
            await _context.SaveChangesAsync();

            return Ok("Categoría eliminada");
        }
    }
}