using Microsoft.AspNetCore.Identity;

namespace Day8_1.Models
{
    public class Client : IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }

        public string Nationality { get; set; } 

        public EducationLevel EducationLevel { get; set; }


    }

    public enum EducationLevel
    {
        HighSchool,
        Bachelors,
        Masters
                

    }
}
