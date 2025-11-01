using Courses.Models.ViewModels;

namespace Courses.Models.Services.Application
{
    public interface ICourseService
    {
        Task<List<CourseViewModel>> GetAllCoursesAsync();
        Task<CourseDetailViewModel> GetCourseByIdAsync(int id);
    }
}
