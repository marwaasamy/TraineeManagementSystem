using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Day8_1.RepoServices.Repos
{
    public class TraineeCourseRepository : ITraineeCourseRepository
    {
        private readonly AppDbContext _context;

        public TraineeCourseRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddTraineeCourse(TraineeCourse course)
        {
            if(course != null)
            {
                _context.TraineeCourses.Add(course);
                _context.SaveChanges();
            }
        }

        public List<TraineeCourse> GetAllTraineeCourses()
        {
            return _context.TraineeCourses.Include(t=>t.Trainee).Include(c=>c.Course).ToList();
        }

        public TraineeCourse GetTraineeCourseById(int Traineeid, int courseId)
        {
            return _context.TraineeCourses.Include(c => c.Course).Include(t => t.Trainee).FirstOrDefault(t => t.TraineeId == Traineeid && t.CourseId == courseId);
        }

        public void RemoveTraineeCourse(int traineeId, int CourseId)
        {
           var traineeCourse = _context.TraineeCourses.FirstOrDefault(t => t.TraineeId == traineeId && t.CourseId == CourseId);
            if(traineeCourse != null)
            {
                _context.TraineeCourses.Remove(traineeCourse);
                _context.SaveChanges();
            }
        }

        public void updateTraineeCourse(TraineeCourse traineeCourse)
        {
            var updatedtraineeCourse = _context.TraineeCourses
                .FirstOrDefault(x =>
                    x.TraineeId == traineeCourse.TraineeId &&
                    x.CourseId == traineeCourse.CourseId);

            if (updatedtraineeCourse != null)
            {
                updatedtraineeCourse.grade = traineeCourse.grade;

                _context.SaveChanges();
            }
        }
    }
}
