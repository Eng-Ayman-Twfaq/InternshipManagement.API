using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Internships
{
    public class UpdateInternshipStatusDto
    {
        [Required(ErrorMessage = "حالة التدريب مطلوبة")]
        [RegularExpression("^(pending|approved|rejected|active|completed|cancelled)$", 
            ErrorMessage = "حالة التدريب غير صالحة")]
        public string Status { get; set; }
        
        public string Comments { get; set; }
    }
}