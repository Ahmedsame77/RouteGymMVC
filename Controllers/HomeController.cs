using Microsoft.AspNetCore.Mvc;

namespace RouteGymMVC.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
