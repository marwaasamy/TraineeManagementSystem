using Day8_1.Models;

namespace Day8_1.Repos.Interfaces
{
    public interface ITraineeRepository
    {
        public List<Trainee> GetAllTrainees();
        public Trainee GetTraineeById(int id);

        public void AddTrainee(Trainee trainee);

        public void UpdateTrainee(Trainee trainee);

        public void DeleteTrainee(int id);
    }
}
