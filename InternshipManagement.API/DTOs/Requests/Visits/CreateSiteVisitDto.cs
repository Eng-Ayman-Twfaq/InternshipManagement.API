using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Visits
{
    public class CreateSiteVisitDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "المدرس مطلوب")]
        public int TeacherId { get; set; }

        [Required(ErrorMessage = "تاريخ الزيارة مطلوب")]
        public DateTime VisitDate { get; set; }

        [Required(ErrorMessage = "رقم الزيارة مطلوب")]
        [Range(1, 10, ErrorMessage = "رقم الزيارة يجب أن يكون بين 1 و 10")]
        public int VisitNumber { get; set; }

        public TimeSpan? VisitTime { get; set; }

        [Range(1, 480, ErrorMessage = "مدة الزيارة بالدقائق يجب أن تكون بين 1 و 480 دقيقة")]
        public int? VisitDurationMinutes { get; set; }

        public string Participants { get; set; }
        public string DiscussionPoints { get; set; }
        public string StudentProgress { get; set; }
        public string Recommendations { get; set; }

        public bool FollowUpRequired { get; set; }
        public string FollowUpActions { get; set; }

        public DateTime? NextVisitDate { get; set; }
        public string VisitReportFilePath { get; set; }
    }
}