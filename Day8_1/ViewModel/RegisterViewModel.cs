using Day8_1.Models;
using System.ComponentModel.DataAnnotations;

namespace Day8_1.ViewModel
{
    public class RegisterViewModel
    {
        [Required]
        public string UserName { get; set; }

        [Required]
        public string FirstName { get; set; }
        [Required]
        public string LastName { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }

        [Required]
        [DataType(DataType.Password)]
        [Compare("Password")]
        public string ConfirmPassword { get; set; }

        [Required]
        public string Nationality { get; set; }

        [Required]
        public EducationLevel EducationLevel { get; set; }
    }
}
