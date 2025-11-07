using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Skills
{
    public class CreateSkillDto
    {
        [Required(ErrorMessage = "اسم المهارة مطلوب")]
        [StringLength(100, ErrorMessage = "اسم المهارة لا يمكن أن يزيد عن 100 حرف")]
        public string SkillName { get; set; }

        [StringLength(100, ErrorMessage = "فئة المهارة لا يمكن أن تزيد عن 100 حرف")]
        public string SkillCategory { get; set; }

        public string Description { get; set; }
    }
}