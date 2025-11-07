using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Skills
{
    public class AddInternshipSkillDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "المهارة مطلوبة")]
        public int SkillId { get; set; }

        [RegularExpression("^(beginner|intermediate|advanced)$", ErrorMessage = "مستوى المهارة غير صالح")]
        public string ProficiencyLevel { get; set; }

        public string Notes { get; set; }
    }
}