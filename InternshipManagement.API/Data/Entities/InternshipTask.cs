using System;

namespace InternshipManagement.API.Data.Entities
{
    public class InternshipTask
    {
        public int task_id { get; set; }
        public int internship_id { get; set; }
        public int supervisor_id { get; set; }
        public string task_title { get; set; }
        public string task_description { get; set; }
        public DateTime assigned_date { get; set; } = DateTime.UtcNow;
        public DateTime deadline { get; set; }
        public string priority { get; set; } // low, medium, high
        public string status { get; set; } // pending, in_progress, completed, overdue
        public DateTime? completion_date { get; set; }
        public string student_notes { get; set; }
        public string supervisor_feedback { get; set; }
        
        // العلاقات
        public Internship Internship { get; set; }
        public SiteSupervisorProfile Supervisor { get; set; }
        public StudentProfile Student { get; set; }
    }
}