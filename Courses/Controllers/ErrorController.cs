using Courses.Models.Services.Application;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Controllers
{
    public class ErrorController : Controller
    {
        public IActionResult Index()
        {
            return ErrorManager.ErrorMessage(this);
        }
    }
}
