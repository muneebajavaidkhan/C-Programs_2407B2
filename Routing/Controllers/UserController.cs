using Microsoft.AspNetCore.Mvc;

namespace Routing.Controllers
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult About(int id)
        {
            return View();
        }
        public IActionResult Info(int id)
        {
            ViewBag.StudentId = id;
            return View();
        }
    }
}
