using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Tasks
{
    public class UpdateTaskStatusDto
    {
        [RegularExpression("^(pending|in_progress|completed|overdue)$", ErrorMessage = "حالة المهمة غير صالحة")]
        public string Status { get; set; }
        
        public string StudentNotes { get; set; }
        public string SupervisorFeedback { get; set; }
    }
}