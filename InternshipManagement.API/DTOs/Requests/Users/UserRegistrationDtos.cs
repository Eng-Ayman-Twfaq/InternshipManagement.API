using System.ComponentModel.DataAnnotations;
using InternshipManagement.API.DTOs.Requests.Users;
namespace InternshipManagement.API.DTOs.Requests.Users
{
    public class RegisterRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        [MinLength(6)]
        public string Password { get; set; }

        [Required]
        [MaxLength(100)]
        public string FirstName { get; set; }

        [Required]
        [MaxLength(100)]
        public string LastName { get; set; }

        [Phone]
        public string PhoneNumber { get; set; }

        [Required]
        [RegularExpression("(Student|Teacher|Supervisor|Admin)")]
        public string Role { get; set; }

        public string Department { get; set; }
        public string University { get; set; }
        public string Major { get; set; }
    }

    //public class StudentRegistrationDto : RegisterRequestDto
    //{
    //    [Required]
    //    public string StudentId { get; set; }

    //    public int? AcademicYear { get; set; }
    //    public string Skills { get; set; }
    //    public string Interests { get; set; }
    //}

    //public class TeacherRegistrationDto : RegisterRequestDto
    //{
    //    [Required]
    //    public string EmployeeId { get; set; }

    //    public string AcademicRank { get; set; }
    //    public string Specialization { get; set; }
    //    public int? YearsOfExperience { get; set; }
    //    public string ResearchInterests { get; set; }
    //}

    //public class SupervisorRegistrationDto : RegisterRequestDto
    //{
    //    [Required]
    //    public string EmployeeId { get; set; }

    //    public string Position { get; set; }
    //    public string Department { get; set; }
    //    public string Expertise { get; set; }
    //    public int? YearsOfExperience { get; set; }
    //    public string ProfessionalBackground { get; set; }
    //}
}