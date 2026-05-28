using Day8_1.Models;

namespace Day8_1.Repos.Interfaces
{
    public interface ITraineeCourseRepository
    {
        public List<TraineeCourse> GetAllTraineeCourses();

        public void AddTraineeCourse(TraineeCourse course);

        public void RemoveTraineeCourse(int traineeId ,int CourseId);

        public TraineeCourse GetTraineeCourseById(int Traineeid,int courseId);

        public void updateTraineeCourse(TraineeCourse traineeCourse);
    }
}
