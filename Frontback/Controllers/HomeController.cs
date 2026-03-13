using Microsoft.AspNetCore.Mvc;

namespace frontBack.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
