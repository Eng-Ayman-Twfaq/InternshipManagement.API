using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Internships
{
    public class CreateInternshipDto
    {
        [Required(ErrorMessage = "رقم الطالب مطلوب")]
        public int StudentId { get; set; }

        [Required(ErrorMessage = "اسم الشركة مطلوب")]
        [StringLength(200, ErrorMessage = "اسم الشركة لا يمكن أن يزيد عن 200 حرف")]
        public string CompanyName { get; set; }

        [Required(ErrorMessage = "مشرف الموقع مطلوب")]
        public int SupervisorId { get; set; }

        [Required(ErrorMessage = "المدرس المشرف مطلوب")]
        public int TeacherId { get; set; }

        [Required(ErrorMessage = "تاريخ البدء مطلوب")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "تاريخ الانتهاء مطلوب")]
        public DateTime EndDate { get; set; }

        [Required(ErrorMessage = "مدة التدريب بالأسبوع مطلوبة")]
        [Range(1, 52, ErrorMessage = "مدة التدريب يجب أن تكون بين 1 و 52 أسبوع")]
        public int DurationWeeks { get; set; }

        [StringLength(200, ErrorMessage = "عنوان التدريب لا يمكن أن يزيد عن 200 حرف")]
        public string InternshipTitle { get; set; }

        public string InternshipDescription { get; set; }

        [Required(ErrorMessage = "حالة التدريب مطلوبة")]
        [RegularExpression("^(pending|approved|rejected|active|completed|cancelled)$", 
            ErrorMessage = "حالة التدريب غير صالحة")]
        public string Status { get; set; } = "pending";

        [Range(0, 2000, ErrorMessage = "إجمالي الساعات يجب أن يكون بين 0 و 2000 ساعة")]
        public int TotalHours { get; set; } = 0;
    }
}