using System;

namespace InternshipManagement.API.Data.Entities
{
    public class StudentProfile
    {
        public int student_id { get; set; }
        public string student_number { get; set; }
        public string major { get; set; }
        public string academic_year { get; set; }
        public string department { get; set; }
        public decimal? gpa { get; set; }
        public DateTime? enrollment_date { get; set; }
        public DateTime? expected_graduation { get; set; }
        
        // العلاقة مع المستخدم
        public User User { get; set; }
    }
}