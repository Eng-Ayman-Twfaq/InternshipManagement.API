using System;

namespace InternshipManagement.API.Data.Entities
{
    public class Report
    {
        public int report_id { get; set; }
        public int internship_id { get; set; }
        public int? task_id { get; set; }
        public string report_title { get; set; }
        public string report_description { get; set; }
        public string report_file_path { get; set; }
        public string report_file_name { get; set; }
        public long? file_size { get; set; }
        public string report_type { get; set; } // weekly, monthly, final, task
        public DateTime submission_date { get; set; }
        public string report_period { get; set; }
        public string status { get; set; } // submitted, under_review, approved, needs_revision
        public string teacher_feedback { get; set; }
        public string supervisor_feedback { get; set; }
        public DateTime? teacher_feedback_date { get; set; }
        public DateTime? supervisor_feedback_date { get; set; }
        public decimal? grade { get; set; }
    }
}