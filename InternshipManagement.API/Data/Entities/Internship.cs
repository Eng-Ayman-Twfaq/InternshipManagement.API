using System;
using System.Collections.Generic;

namespace InternshipManagement.API.Data.Entities
{
    public class Internship
    {
        public int internship_id { get; set; }
        public int student_id { get; set; }
        public string company_name { get; set; }
        public int supervisor_id { get; set; }
        public int teacher_id { get; set; }
        public DateTime start_date { get; set; }
        public DateTime end_date { get; set; }
        public int duration_weeks { get; set; }
        public string internship_title { get; set; }
        public string internship_description { get; set; }
        public string status { get; set; } // pending, approved, rejected, active, completed, cancelled
        public int total_hours { get; set; }
        public DateTime created_at { get; set; } = DateTime.UtcNow;
        public DateTime updated_at { get; set; } = DateTime.UtcNow;
        
        // العلاقات
        public StudentProfile Student { get; set; }
        public SiteSupervisorProfile Supervisor { get; set; }
        public TeacherProfile Teacher { get; set; }
        public ICollection<InternshipTask> Tasks { get; set; } = new List<InternshipTask>();
    }
}