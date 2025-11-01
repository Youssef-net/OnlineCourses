using Courses.Models.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;


namespace Courses.Models.Services.Application
{
    public class ErrorManager
    {
        public static ViewResult ErrorMessage(Controller controller)
        {
            var feature = controller.HttpContext.Features.Get<IExceptionHandlerPathFeature>();
            var ex = feature?.Error;
            if(ex.InnerException != null)
            {
                    controller.ViewData["Title"] = "Errore";
                    return controller.View();
            } else
            {
                switch (ex)
                {
                    case CourseNotFoundException exc:
                        controller.ViewData["Title"] = "Corso non trovato!";
                        controller.Response.StatusCode = 404;
                        return controller.View("CourseNotFound");
                    default:
                        controller.ViewData["Title"] = "Errore";
                        return controller.View();
                }
            }
        }
    }
}
