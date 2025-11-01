using Courses.Models.Exceptions;
using Courses.Models.Services.Infrastructure;
using Courses.Models.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace Courses.Models.Services.Application
{
    public class EfCoreCourseService : ICourseService
    {
        private readonly OnlineCoursesDbContext _dbContext;
        private readonly ILogger<EfCoreCourseService> _logger;

        public EfCoreCourseService(OnlineCoursesDbContext dbContext, ILogger<EfCoreCourseService> logger)
        {
            _dbContext = dbContext;
            _logger = logger;
        }
        public async Task<List<CourseViewModel>> GetAllCoursesAsync()
        {
            IQueryable<CourseViewModel> queryLinq = _dbContext.Courses
                 .AsNoTracking()
                 .Select(c => new CourseViewModel
                 {
                     Id = c.Id,
                     Title = c.Title,
                     ImagePath = c.ImagePath,
                     Author = c.Author,
                     Rating = c.Rating,
                     CurrentPrice = c.CurrentPrice,
                     FullPrice = c.FullPrice,
                     //CurrentPriceAmount = c.CurrentPrice.Amount,
                     //CurrentPriceCurrency = c.CurrentPrice.Currency,
                     //FullPriceAmount = c.FullPrice.Amount,
                     //FullPriceCurrency = c.FullPrice.Currency
                 });
                List<CourseViewModel> courses = await queryLinq.ToListAsync();
            return courses;
        }

        public async Task<CourseDetailViewModel> GetCourseByIdAsync(int id)
        {
            _logger.LogInformation("{id} corso richiesto", id);
            CourseDetailViewModel? course = await _dbContext.Courses
                .AsNoTracking()
                .Where(c => c.Id == id)
                .Select(c => new CourseDetailViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    ImagePath = c.ImagePath,
                    Author = c.Author,
                    Rating = c.Rating,
                    CurrentPrice = c.CurrentPrice,
                    FullPrice = c.FullPrice,
                    Lessons = c.Lessons.Select(l => new LessonViewModel
                    {
                        Id = l.Id,
                        Title = l.Title,
                        Duration = l.Duration,
                    })
                    .ToList(),
                })
                .SingleOrDefaultAsync(); //Restituisce il primo elemento dell'elenco, ma solleva excep se elementi = 0 || elementi>1
            if(course == null)
            {
                throw new CourseNotFoundException(id);
            }
            return course;
        }
    }
}
