using System;

namespace InternshipManagement.API.Data.Entities
{
    public class SiteVisit
    {
        public int visit_id { get; set; }
        public int internship_id { get; set; }
        public int teacher_id { get; set; }
        public DateTime visit_date { get; set; }
        public int visit_number { get; set; }
        public TimeSpan? visit_time { get; set; }
        public int? visit_duration_minutes { get; set; }
        public string participants { get; set; }
        public string discussion_points { get; set; }
        public string student_progress { get; set; }
        public string recommendations { get; set; }
        public bool follow_up_required { get; set; }
        public string follow_up_actions { get; set; }
        public DateTime? next_visit_date { get; set; }
        public string visit_report_file_path { get; set; }
        public DateTime created_at { get; set; }
    }
}