using Microsoft.AspNetCore.Mvc;

namespace Lab_Report_7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}