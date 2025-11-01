using Courses.Models.Services.Application;
using Courses.Models.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Controllers
{
    public class CoursesController : Controller
    {
        private readonly ICourseService courseService;
        public CoursesController(ICourseService courseService)
        {
            this.courseService = courseService;
        }
        public async Task<IActionResult> IndexAsync()
        {
            ViewData["Title"] = "Catalogo corsi";
            List<CourseViewModel> courses = await courseService.GetAllCoursesAsync();
            return View(courses);
        }
        public async Task<IActionResult> DetailsAsync(int id)
        {
            CourseDetailViewModel course = await courseService.GetCourseByIdAsync(id);
            ViewBag.Title = course.Title;
            return View(course);
        }
    }
}
