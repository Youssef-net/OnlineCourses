using Microsoft.AspNetCore.Mvc;

namespace Courses.Controllers
{
    public class CoursesController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        
        public IActionResult Details(string id)
        {
            return Content($"DetailIDs {id}");
        }
    }
}
