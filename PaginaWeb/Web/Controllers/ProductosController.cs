using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Web.Data;

namespace Web.Controllers
{
    public class ProductosController : Controller
    {
        private readonly AppDbContext _context;

        public ProductosController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var listaProductos = _context.Productos
                                         .Include(p => p.Variantes)
                                         .Where(p => p.Activo == true)
                                         .ToList();

            return View(listaProductos);
        }
    }
}