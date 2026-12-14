using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebSocket.MVCClientA.Models;

namespace WebSocket.MVCClientA.Controllers
{
    public class HomeController(IConfiguration configuration) : Controller
    {
        public IActionResult Index()
        {
            ViewData["ClientName"] = "Client A";
            ViewData["ClientInitial"] = "A";
            ViewData["ChatHubUrl"] = $"{configuration["ChatApiBaseUrl"]?.TrimEnd('/')}/chatHub";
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
