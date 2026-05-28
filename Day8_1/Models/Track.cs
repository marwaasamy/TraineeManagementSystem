using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Day8_1.Models
{
    public class Track
    {
        [Key]
      public int Id { get; set; }

        [Required]
        [MaxLength(10)]
        public string Name { get; set; }

        [Required]
        [MaxLength(100)]
        public string Description { get; set; }

        public virtual IEnumerable<Trainee>? Trainees { get; set; }
    }

 
}
