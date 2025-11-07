using System;

namespace InternshipManagement.API.Data.Entities
{
    public class Meeting
    {
        public int meeting_id { get; set; }
        public int internship_id { get; set; }
        public string meeting_title { get; set; }
        public DateTime meeting_date { get; set; }
        public int? duration_minutes { get; set; }
        public string meeting_type { get; set; } // weekly, progress, evaluation, general
        public string participants { get; set; }
        public string agenda { get; set; }
        public string minutes { get; set; }
        public string decisions_made { get; set; }
        public DateTime? next_meeting_date { get; set; }
        public int? created_by { get; set; }
        public DateTime created_at { get; set; }
    }
}