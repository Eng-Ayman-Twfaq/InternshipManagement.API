using System;
using InternshipManagement.API.Data.Entities;

namespace InternshipManagement.API.DTOs.Requests.Internships
{
    public class InternshipDetailsDto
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
        public string status { get; set; }
        public int total_hours { get; set; }
        public DateTime created_at { get; set; }
        public DateTime updated_at { get; set; }
        
        // البيانات المتعلقة بالطالب
        public string StudentName { get; set; }
        public string StudentEmail { get; set; }
        public string StudentNumber { get; set; }
        public string Major { get; set; }
        
        // البيانات المتعلقة بالمشرف
        public string SupervisorName { get; set; }
        public string SupervisorEmail { get; set; }
        public string SupervisorCompany { get; set; }
        
        // البيانات المتعلقة بالمدرس
        public string TeacherName { get; set; }
        public string TeacherEmail { get; set; }
        public string TeacherSpecialization { get; set; }
    }
}