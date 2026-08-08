using Microsoft.AspNetCore.Mvc;

namespace HttpMvcDemo.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Welcome to ASP.NET Core MVC";
            return View();
        }
    }
}