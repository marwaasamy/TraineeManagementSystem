using System.ComponentModel.DataAnnotations;

namespace Day8_1.Models
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [MaxLength(50)]
        public string Subject { get; set; }

        [Required]
        [Range(0, 100)]
        public float grade { get; set; }

        public virtual IEnumerable<TraineeCourse>? traineeCourse { get; set; }
    }
}
