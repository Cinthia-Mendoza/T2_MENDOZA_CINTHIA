using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using T2_MENDOZA_CINTHIA.Models;

namespace T2_MENDOZA_CINTHIA.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
        public IActionResult IngramMicro()
        {
            return View();
        }

        public IActionResult GrupoDeltron()
        {
            return View();
        }

        public IActionResult TdSynnex()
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