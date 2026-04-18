using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ExamenPOO_20252100084.Data;
using ExamenPOO_20252100084.Models;

namespace ExamenPOO_20252100084.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InventarioController : ControllerBase
    {
        private readonly AppDbContext _context;

        public InventarioController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet("resumen")]
        public async Task<IActionResult> Resumen()
        {
            var totalCategorias = await _context.Categorias.CountAsync();

            var productos = await _context.Productos.ToListAsync();

            if (productos.Count == 0)
            {
                return Ok(new
                {
                    TotalCategorias = totalCategorias,
                    TotalProductos = 0,
                    ProductoMasCaro = new { Nombre = "N/A", PrecioVenta = 0m },
                    ProductoMasBarato = new { Nombre = "N/A", PrecioVenta = 0m },
                    ValorTotalInventario = 0m,
                    ProductosSinStock = new List<string>()
                });
            }

            var masCaro = productos.OrderByDescending(p => p.PrecioVenta).First();
            var masBarato = productos.OrderBy(p => p.PrecioVenta).First();

            decimal valorTotalInventario = productos.Sum(p => p.PrecioVenta * p.Stock);

            var sinStock = productos
                .Where(p => p.Stock == 0)
                .Select(p => p.Nombre)
                .ToList();

            return Ok(new
            {
                TotalCategorias = totalCategorias,
                TotalProductos = productos.Count,

                ProductoMasCaro = new
                {
                    Nombre = masCaro.Nombre,
                    PrecioVenta = masCaro.PrecioVenta
                },

                ProductoMasBarato = new
                {
                    Nombre = masBarato.Nombre,
                    PrecioVenta = masBarato.PrecioVenta
                },

                ValorTotalInventario = Math.Round(valorTotalInventario, 2),

                ProductosSinStock = sinStock
            });
        }
    }
}