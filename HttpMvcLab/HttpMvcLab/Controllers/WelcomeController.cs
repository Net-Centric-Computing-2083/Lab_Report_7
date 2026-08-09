using Microsoft.AspNetCore.Mvc;

namespace HttpMvcLab.Controllers
{
    public class WelcomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
