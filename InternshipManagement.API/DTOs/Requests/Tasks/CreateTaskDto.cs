using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Tasks
{
    public class CreateTaskDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "مشرف الموقع مطلوب")]
        public int SupervisorId { get; set; }

        [Required(ErrorMessage = "عنوان المهمة مطلوب")]
        [StringLength(200, ErrorMessage = "عنوان المهمة لا يمكن أن يزيد عن 200 حرف")]
        public string TaskTitle { get; set; }

        public string TaskDescription { get; set; }

        [Required(ErrorMessage = "تاريخ الاستحقاق مطلوب")]
        public DateTime Deadline { get; set; }

        [RegularExpression("^(low|medium|high)$", ErrorMessage = "أولوية المهمة غير صالحة")]
        public string Priority { get; set; } = "medium";

        [RegularExpression("^(pending|in_progress|completed|overdue)$", ErrorMessage = "حالة المهمة غير صالحة")]
        public string Status { get; set; } = "pending";
    }
}