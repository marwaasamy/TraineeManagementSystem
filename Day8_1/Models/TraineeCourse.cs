using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day8_1.Models
{
    public class TraineeCourse
    {
        public int TraineeId { get; set; }

        public int CourseId { get; set; }

        public float grade { get; set; }

        public virtual Trainee? Trainee { get; set; }

        public virtual Course? Course {  get; set; }
    }
}
