using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using TiendaWed.Data;
using TiendaWed.Models;

namespace TiendaWed.Areas.Cliente.Controllers
{
    [Area("Cliente")]
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context;

        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Mostrar todas las cervezas
        public async Task<IActionResult> Index()
        {
            var cervezas = _context.Cerveza
                .Include(c => c.Estilo);

            return View(await cervezas.ToListAsync());
        }

        // Mostrar detalles de una cerveza
        public async Task<IActionResult> Detalles(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var cerveza = await _context.Cerveza
                .Include(c => c.Estilo)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (cerveza == null)
            {
                return NotFound();
            }

            return View(cerveza);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}