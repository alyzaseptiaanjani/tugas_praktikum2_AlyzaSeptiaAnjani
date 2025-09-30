using Microsoft.AspNetCore.Mvc;

namespace project.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
