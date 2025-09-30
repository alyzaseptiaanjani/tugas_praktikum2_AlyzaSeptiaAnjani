using Microsoft.AspNetCore.Mvc;

namespace project.Controllers
{
    public class LoginController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return View(); // Views/Login/Index.cshtml
        }

        [HttpPost]
        public IActionResult Index(string username, string password)
        {
            if (username == "anjani" && password == "2119")
            {
                return RedirectToAction("Index", "Dashboard");
            }

            ViewBag.Error = "Username atau password salah";
            return View();
        }
    }
}
