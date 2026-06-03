using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using YemekTarifleri.Models;
using Microsoft.EntityFrameworkCore;
using YemekTarifleri.Data;

namespace YemekTarifleri.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly AppDbContext _context;

        public HomeController(ILogger<HomeController> logger, AppDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        // Tarayýcýnýn bu sayfayý önbelleðe almasýný kesin olarak yasaklýyorum.
        [ResponseCache(Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Index()
        {
            var recipes = _context.Recipes
                           .Include(r => r.Category)
                           .Include(r => r.User)
                           .ToList();

            return View(recipes);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
