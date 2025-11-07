using System.ComponentModel.DataAnnotations;
using InternshipManagement.API.DTOs.Requests.Auth;
namespace InternshipManagement.API.DTOs.Requests.Users
{
    public class StudentRegistrationDto : RegisterRequestDto
    {
        [Required(ErrorMessage = "رقم الطالب مطلوب")]
        [StringLength(20, ErrorMessage = "رقم الطالب لا يمكن أن يزيد عن 20 حرف")]
        public string StudentNumber { get; set; }

        [Required(ErrorMessage = "التخصص مطلوب")]
        [StringLength(100, ErrorMessage = "التخصص لا يمكن أن يزيد عن 100 حرف")]
        public string Major { get; set; }

        [Required(ErrorMessage = "السنة الدراسية مطلوبة")]
        [StringLength(10, ErrorMessage = "السنة الدراسية لا يمكن أن تزيد عن 10 أحرف")]
        public string AcademicYear { get; set; }

        public string Department { get; set; }

        [Range(0, 4.0, ErrorMessage = "المعدل يجب أن يكون بين 0 و 4.0")]
        public decimal? Gpa { get; set; }

        public string EnrollmentDate { get; set; }
        public string ExpectedGraduation { get; set; }
    }
}