using Microsoft.AspNetCore.Mvc;

namespace HospitalProject.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
        public IActionResult Privacy() => View();
    }
}
