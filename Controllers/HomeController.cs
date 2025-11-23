using System.Diagnostics;
using inexstudioca.Models;
using Microsoft.AspNetCore.Mvc;

namespace inexstudioca.Controllers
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
        public IActionResult interior()
        {
            return View();
        }
        public IActionResult exterior()
        {
            return View();
        }
        public IActionResult coating()
        {
            return View();
        }
        public IActionResult interiordesign()
        {
            return View();
        }
        public IActionResult form()
        {
            return View();
        }
        public IActionResult thankyou() 
        {
            return View();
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