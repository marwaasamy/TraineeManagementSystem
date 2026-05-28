using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day8_1.Models
{
    public class Trainee
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Name { get; set; }

        [Required]
        public Gender gender { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [Phone]
        public string Phone { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateTime Birthdate { get; set; }

        [ForeignKey("track")]
        public int TrackId { get; set; }

        public virtual Track? track { get; set; }

        public IEnumerable<TraineeCourse>? traineeCourses {  get; set; }
    }

    public enum Gender
    {
        Female,
        Male
    }
}
