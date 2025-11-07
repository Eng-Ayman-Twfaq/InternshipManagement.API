// InternshipManagement.API/Data/Entities/Task.cs
using System;

namespace InternshipManagement.API.Data.Entities
{
    public class TaskItem
    {
        public TaskItem() { }
        public int task_id { get; set; }
        public int internship_id { get; set; }
        public int? supervisor_id { get; set; }
        public string task_title { get; set; } = string.Empty;
        public string task_description { get; set; } = string.Empty;
        public DateTime assigned_date { get; set; }
        public DateTime? deadline { get; set; }
        public string priority { get; set; } = "Medium";
        public string status { get; set; } = "Pending";
        public DateTime? completion_date { get; set; }
        public string? student_notes { get; set; }
        public string? supervisor_feedback { get; set; }

        // Navigation properties (اختياري)
        public SiteSupervisorProfile? Supervisor { get; set; }
        public Internship? Internship { get; set; }
        public StudentProfile? Student { get; set; }

    }
}