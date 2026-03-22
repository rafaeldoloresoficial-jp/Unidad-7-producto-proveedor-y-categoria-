using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductosAPI.Data;
using ProductosAPI.Models;

namespace ProductosAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductosController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public ProductosController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Producto>>> GetProductos()
        {
            return await _context.Productos
                .Include(p => p.Categoria)
                .Include(p => p.Proveedor)
                .ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Producto>> PostProducto(Producto producto)
        {
            _context.Productos.Add(producto);
            await _context.SaveChangesAsync();

            return Ok(producto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> PutProducto(int id, Producto producto)
        {
            if (id != producto.Id) return BadRequest();

            _context.Entry(producto).State = EntityState.Modified;
            await _context.SaveChangesAsync();

            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProducto(int id)
        {
            var producto = await _context.Productos.FindAsync(id);

            if (producto == null) return NotFound();

            _context.Productos.Remove(producto);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        // ENDPOINT DE AGREGACIÓN

        [HttpGet("estadisticas")]
        public async Task<IActionResult> Estadisticas()
        {
            var productos = await _context.Productos.ToListAsync();

            var max = productos.OrderByDescending(p => p.Precio).FirstOrDefault();
            var min = productos.OrderBy(p => p.Precio).FirstOrDefault();
            var suma = productos.Sum(p => p.Precio);
            var promedio = productos.Average(p => p.Precio);

            return Ok(new
            {
                ProductoMasCaro = max,
                ProductoMasBarato = min,
                SumaPrecios = suma,
                PrecioPromedio = promedio
            });
        }

        [HttpGet("categoria/{id}")]
        public async Task<IActionResult> ProductosPorCategoria(int id)
        {
            var productos = await _context.Productos
                .Where(p => p.IdCategoria == id)
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("proveedor/{id}")]
        public async Task<IActionResult> ProductosPorProveedor(int id)
        {
            var productos = await _context.Productos
                .Where(p => p.IdProveedor == id)
                .ToListAsync();

            return Ok(productos);
        }

        [HttpGet("total")]
        public async Task<IActionResult> TotalProductos()
        {
            var total = await _context.Productos.CountAsync();
            return Ok(total);
        }
    }
}