using System.ComponentModel.DataAnnotations;
using InternshipManagement.API.DTOs.Requests.Auth;
namespace InternshipManagement.API.DTOs.Requests.Users
{
    public class SupervisorRegistrationDto : RegisterRequestDto
    {
        [Required(ErrorMessage = "اسم الشركة مطلوب")]
        [StringLength(200, ErrorMessage = "اسم الشركة لا يمكن أن يزيد عن 200 حرف")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "المسمى الوظيفي مطلوب")]
        [StringLength(100, ErrorMessage = "المسمى الوظيفي لا يمكن أن يزيد عن 100 حرف")]
        public string Position { get; set; }

        public string Department { get; set; }
        public string CompanyAddress { get; set; }

        [Phone(ErrorMessage = "صيغة رقم الهاتف غير صحيحة")]
        public string CompanyPhone { get; set; }

        [EmailAddress(ErrorMessage = "صيغة البريد الإلكتروني للشركة غير صحيحة")]
        public string CompanyEmail { get; set; }

        public string CompanyWebsite { get; set; }

        [Range(1, 50, ErrorMessage = "سنوات الخبرة يجب أن تكون بين 1 و 50 سنة")]
        public int? YearsOfExperience { get; set; }

        public string Specialization { get; set; }
    }
}