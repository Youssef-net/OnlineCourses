//using Courses.Models.Services.Infrastructure;
//using Courses.Models.ViewModels;
//using System.Data;

//namespace Courses.Models.Services.Application
//{
//    public class AdoNetCourseService : ICourseService
//    {
//        private readonly IDatabaseAccessor db;

//        public AdoNetCourseService(IDatabaseAccessor db)
//        {
//            this.db = db;
//        }

//        public async Task<CourseDetailViewModel> GetCourseByIdAsync(int id)
//        {
//            FormattableString query = $"""
//                SELECT Id, Title, Description, ImagePath, Author, Rating,
//                FullPrice_Amount, FullPrice_Currency, CurrentPrice_Amount, CurrentPrice_Currency FROM Courses WHERE Id={id};
//                SELECT Id, Title, Description, Duration FROM Lessons WHERE CourseId={id}
//                """;
//            DataSet dataSet= await db.QueryAsync(query);

//            //Course
//            var courseTable= dataSet.Tables[0];
//            if (courseTable.Rows.Count != 1)
//            {
//                throw new InvalidOperationException($"must be exactly 1 row");
//            }
//            var courseRow = courseTable.Rows[0];
//            var courseDetailViewModel = CourseDetailViewModel.FromDataRow(courseRow);

//            //Course lessons
//            var lessonsTable = dataSet.Tables[1];

//            foreach( DataRow lessonRow in lessonsTable.Rows )
//            {
//                LessonViewModel lessonViewModel = LessonViewModel.FromDataRow(lessonRow);
//                courseDetailViewModel.Lessons.Add( lessonViewModel );
//            }
//            return courseDetailViewModel;
//        }

//        public async Task<List<CourseViewModel>> GetAllCoursesAsync()
//        {
//            var coursesList = new List<CourseViewModel>();
//            FormattableString query = $"""
//                SELECT Id, Title, ImagePath, Author, Rating, 
//                FullPrice_Amount, FullPrice_Currency,
//                CurrentPrice_Amount, CurrentPrice_Currency
//                FROM Courses
//                """;
//            DataSet dataSet = await db.QueryAsync(query);
//            var dataTable = dataSet.Tables[0];
//            foreach(DataRow courseRow in dataTable.Rows)
//            {
//                CourseViewModel course = CourseViewModel.FromDataRow(courseRow);
//                coursesList.Add(course);
//            }
//           return coursesList;
//        }
//    }
//}
