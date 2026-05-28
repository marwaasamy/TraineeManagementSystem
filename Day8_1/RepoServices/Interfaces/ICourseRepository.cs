using Day8_1.Models;

namespace Day8_1.Repos.Interfaces
{
    public interface ICourseRepository
    {
        public List<Course> GetAllCourses();
        public Course GetCourseById(int id);

        public void AddCourse(Course course);

        public void UpdateCourse(Course course);

        public void DeleteCourse(int id);
    }
}
