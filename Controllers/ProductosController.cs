using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenPOO_20252100084.Data;
using ExamenPOO_20252100084.Models;

namespace ExamenPOO_20252100084.Controllers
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
        public async Task<IActionResult> Get()
        {
            var productos = await _context.Productos
                .Include(p => p.Categoria)
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var producto = await _context.Productos
                .Include(p => p.Categoria)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (producto == null)
                return NotFound("Producto no encontrado");

            return Ok(producto);
        }

        [HttpPost]
        public async Task<IActionResult> Post(Producto producto)
        {
            if (string.IsNullOrWhiteSpace(producto.Nombre) || producto.Nombre.Length > 150)
                return BadRequest("Nombre inválido");

            if (producto.PrecioCompra <= 0)
                return BadRequest("PrecioCompra debe ser mayor a 0");

            if (producto.PrecioVenta <= producto.PrecioCompra)
                return BadRequest("PrecioVenta debe ser mayor que PrecioCompra");

            if (producto.Stock < 0)
                return BadRequest("Stock no puede ser negativo");

            var categoria = await _context.Categorias.FindAsync(producto.CategoriaId);

            if (categoria == null)
                return NotFound("La categoría no existe");

            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return Ok(producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Put(int id, Producto producto)
        {
            var prod = await _context.Productos.FindAsync(id);

            if (prod == null)
                return NotFound("Producto no encontrado");

            prod.Nombre = producto.Nombre;
            prod.Descripcion = producto.Descripcion;
            prod.PrecioCompra = producto.PrecioCompra;
            prod.PrecioVenta = producto.PrecioVenta;
            prod.Stock = producto.Stock;
            prod.CategoriaId = producto.CategoriaId;

            await _context.SaveChangesAsync();

            return Ok(prod);
        }
        
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null)
                return NotFound("Producto no encontrado");

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return Ok("Producto eliminado");
        }

        [HttpGet("{id}/rentabilidad")]
        public async Task<IActionResult> Rentabilidad(int id)
        {
            var producto = await _context.Productos.FindAsync(id);
            if (producto == null)
            return NotFound("Producto no encontrado");

            decimal utilidad = producto.PrecioVenta - producto.PrecioCompra;
            decimal margen = producto.PrecioCompra == 0
        ? 0
        : utilidad / producto.PrecioCompra * 100;

            decimal valorInventario = producto.PrecioVenta * producto.Stock;
            decimal costoInventario = producto.PrecioCompra * producto.Stock;
            decimal gananciaPotencial = utilidad * producto.Stock;

            var resultado = new
        {
            Utilidad = Math.Round(utilidad, 2),
            MargenGanancia = Math.Round(margen, 2),
            ValorInventario = Math.Round(valorInventario, 2),
            CostoInventario = Math.Round(costoInventario, 2),
            GananciaPotencial = Math.Round(gananciaPotencial, 2),
            advertencia = producto.Stock == 0 ? "El producto no tiene stock disponible" : null
        };

        return Ok(resultado);
        }
    }}