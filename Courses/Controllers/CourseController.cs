using Microsoft.AspNetCore.Mvc;

namespace Courses.Controllers
{
    public class CourseController : Controller
    {
        public IActionResult Index()
        {
            return Content("INdex");
        }
        
        public IActionResult Details(string id)
        {
            return Content($"DetailIDs {id}");
        }
    }
}
