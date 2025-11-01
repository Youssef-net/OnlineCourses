using Courses.Models.Entities;
using Courses.Models.Enums;
using Courses.Models.ValueTypes;
using System.Data;
using System.Reflection;

namespace Courses.Models.ViewModels
{
    public class CourseViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public string ImagePath { get; set; }
        public double Rating { get; set; }
        public Money FullPrice { get; set; }
        public Money CurrentPrice { get; set; }
        public decimal CurrentPriceAmount { get; internal set; }
        public Currency CurrentPriceCurrency { get; internal set; }
        public decimal FullPriceAmount { get; internal set; }
        public Currency FullPriceCurrency { get; internal set; }

        public static CourseViewModel FromEntity(Course c)
        {
            var courseViewModel = new CourseViewModel
            {
                Id = c.Id,
                Title = c.Title,
                ImagePath = c.ImagePath,
                Author = c.Author,
                Rating = c.Rating,
                FullPrice = new Money(Enum.Parse<Currency>(Convert.ToString(c.FullPrice.Currency)), c.FullPrice.Amount),
                CurrentPrice = new Money(Enum.Parse<Currency>(Convert.ToString(c.CurrentPrice.Currency)), c.CurrentPrice.Amount),
                //FullPriceAmount = c.FullPrice.Amount,
                //FullPriceCurrency = Enum.Parse<Currency>(Convert.ToString(c.FullPrice.Currency)),
                //CurrentPriceAmount = c.CurrentPrice.Amount,
                //CurrentPriceCurrency = Enum.Parse<Currency>(Convert.ToString(c.CurrentPrice.Currency)),
            };
            return courseViewModel;
        
        }
    }
}
