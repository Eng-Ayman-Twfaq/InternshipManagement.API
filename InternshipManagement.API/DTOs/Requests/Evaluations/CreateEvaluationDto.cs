using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Evaluations
{
    public class CreateEvaluationDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "المشرف مطلوب")]
        public int SupervisorId { get; set; }

        [Required(ErrorMessage = "تاريخ التقييم مطلوب")]
        public DateTime EvaluationDate { get; set; }

        [Range(1, 10, ErrorMessage = "درجة الاحترافية يجب أن تكون بين 1 و 10")]
        public int? ProfessionalismScore { get; set; }

        [Range(1, 10, ErrorMessage = "درجة المهارات التقنية يجب أن تكون بين 1 و 10")]
        public int? TechnicalSkillsScore { get; set; }

        [Range(1, 10, ErrorMessage = "درجة التواصل يجب أن تكون بين 1 و 10")]
        public int? CommunicationScore { get; set; }

        [Range(1, 10, ErrorMessage = "درجة العمل الجماعي يجب أن تكون بين 1 و 10")]
        public int? TeamworkScore { get; set; }

        [Range(1, 10, ErrorMessage = "درجة حل المشاكل يجب أن تكون بين 1 و 10")]
        public int? ProblemSolvingScore { get; set; }

        [Range(1, 10, ErrorMessage = "درجة الحضور يجب أن تكون بين 1 و 10")]
        public int? AttendanceScore { get; set; }

        [Range(1, 10, ErrorMessage = "الدرجة الإجمالية يجب أن تكون بين 1 و 10")]
        public decimal? OverallScore { get; set; }

        public string Strengths { get; set; }
        public string AreasForImprovement { get; set; }
        public string FinalComments { get; set; }

        [RegularExpression("^(excellent|good|satisfactory|needs_improvement)$", 
            ErrorMessage = "التوصية غير صالحة")]
        public string Recommendation { get; set; }

        public bool IsFinal { get; set; }
    }
}