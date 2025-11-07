namespace InternshipManagement.API.Data.Entities
{
    public class TeacherProfile
    {
        public int teacher_id { get; set; }
        public string employee_id { get; set; }
        public string specialization { get; set; }
        public string department { get; set; }
        public string office_location { get; set; }
        public string office_hours { get; set; }
        public string academic_rank { get; set; }
        
        // العلاقة مع المستخدم
        public User User { get; set; }
    }
}