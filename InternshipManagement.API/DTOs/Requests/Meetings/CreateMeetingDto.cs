using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Meetings
{
    public class CreateMeetingDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        [Required(ErrorMessage = "عنوان الاجتماع مطلوب")]
        [StringLength(200, ErrorMessage = "عنوان الاجتماع لا يمكن أن يزيد عن 200 حرف")]
        public string MeetingTitle { get; set; }

        [Required(ErrorMessage = "تاريخ الاجتماع مطلوب")]
        public DateTime MeetingDate { get; set; }

        [Range(1, 480, ErrorMessage = "مدة الاجتماع بالدقائق يجب أن تكون بين 1 و 480 دقيقة")]
        public int? DurationMinutes { get; set; }

        [RegularExpression("^(weekly|progress|evaluation|general)$", ErrorMessage = "نوع الاجتماع غير صالح")]
        public string MeetingType { get; set; }

        public string Participants { get; set; }
        public string Agenda { get; set; }
        public string Minutes { get; set; }
        public string DecisionsMade { get; set; }

        public DateTime? NextMeetingDate { get; set; }
    }
}