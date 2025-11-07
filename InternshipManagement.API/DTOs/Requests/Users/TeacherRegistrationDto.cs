using System.ComponentModel.DataAnnotations;
using InternshipManagement.API.DTOs.Requests.Auth;
namespace InternshipManagement.API.DTOs.Requests.Users
{
    public class TeacherRegistrationDto : RegisterRequestDto
    {
        [Required(ErrorMessage = "رقم الموظف مطلوب")]
        [StringLength(20, ErrorMessage = "رقم الموظف لا يمكن أن يزيد عن 20 حرف")]
        public string EmployeeId { get; set; }

        [Required(ErrorMessage = "التخصص مطلوب")]
        [StringLength(200, ErrorMessage = "التخصص لا يمكن أن يزيد عن 200 حرف")]
        public string Specialization { get; set; }

        [Required(ErrorMessage = "القسم مطلوب")]
        [StringLength(100, ErrorMessage = "القسم لا يمكن أن يزيد عن 100 حرف")]
        public string Department { get; set; }

        public string OfficeLocation { get; set; }
        public string OfficeHours { get; set; }
        public string AcademicRank { get; set; }
    }
}