using Day8_1.Models;
using Day8_1.Repos.Interfaces;

namespace Day8_1.RepoServices.Repos
{
    public class CourseRepository : ICourseRepository
    {

        private readonly AppDbContext _context;

        public CourseRepository(AppDbContext context)
        {
            _context = context;
        }
        public void AddCourse(Course course)
        {
            if (course != null)
            {
                _context.Courses.Add(course);
                _context.SaveChanges();
            }
        }

        public void DeleteCourse(int id)
        {
            var course = _context.Courses.FirstOrDefault(c => c.Id == id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                _context.SaveChanges();
            }
        }

        public List<Course> GetAllCourses()
        {
            return _context.Courses.ToList();
        }

        public Course GetCourseById(int id)
        {
            return _context.Courses.FirstOrDefault(c => c.Id == id);
        }

        public void UpdateCourse(Course course)
        {
            if (course != null)
            {
                var updatedCourse = _context.Courses.FirstOrDefault(c=>c.Id == course.Id);
                updatedCourse.Subject= course.Subject;
                updatedCourse.grade= course.grade;

                _context.SaveChanges();
            }
        }
    }
}
