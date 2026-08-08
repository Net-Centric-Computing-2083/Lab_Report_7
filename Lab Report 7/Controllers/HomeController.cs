using Microsoft.AspNetCore.Mvc;

namespace LabReport7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}