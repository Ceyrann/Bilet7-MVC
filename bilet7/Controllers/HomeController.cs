using Microsoft.AspNetCore.Mvc;

namespace bilet7.Contrallers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
