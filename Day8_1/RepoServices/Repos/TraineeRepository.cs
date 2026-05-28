using Day8_1.Models;
using Day8_1.Repos.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Day8_1.RepoServices.Repos
{
    public class TraineeRepository : ITraineeRepository
    {
            private readonly AppDbContext _context;
        public TraineeRepository(AppDbContext context) 
        {
            _context = context;
        }
        public void AddTrainee(Trainee trainee)
        {
            if (trainee != null)
            {
                _context.Trainees.Add(trainee);
                _context.SaveChanges();
            }
        }

        public void DeleteTrainee(int id)
        {
            var trainee = _context.Trainees.FirstOrDefault(t => t.Id == id);

            if(trainee != null)
            {
                _context.Remove(trainee);
                _context.SaveChanges();
            }
        }

        public List<Trainee> GetAllTrainees()
        {
           return _context.Trainees.Include(t=>t.track).ToList();
        }

        public Trainee GetTraineeById(int id)
        {
            return _context.Trainees.Include(t=>t.track).FirstOrDefault(t => t.Id == id);
        }

        public void UpdateTrainee(Trainee trainee)
        {
            if (trainee != null)
            {
                var updatedTrainee = _context.Trainees.FirstOrDefault(t => t.Id == trainee.Id);
                updatedTrainee.Name= trainee.Name;
                updatedTrainee.Birthdate= trainee.Birthdate;
                updatedTrainee.Phone = trainee.Phone;
                updatedTrainee.gender = trainee.gender;
                updatedTrainee.TrackId = trainee.TrackId;

                _context.SaveChanges();
            }
        }
    }
}
