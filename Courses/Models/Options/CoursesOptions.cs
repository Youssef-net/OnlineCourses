namespace Courses.Models.Options
{
    public class CoursesOptions
    {
        public int PerPage { get; set; }
        public CourseOrdeOptions Order { get; set; }
    }

    public class CourseOrdeOptions
    {
        public string By { get; set; }
        public bool Ascending { get; set; }
        public string[] Allow { get; set; }
    }

}
