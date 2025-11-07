using System;

namespace InternshipManagement.API.Data.Entities
{
    public class User
    {
        public int user_id { get; set; }
        public string username { get; set; }
        public string email { get; set; }
        public string password_hash { get; set; }
        public string user_type { get; set; } // student, supervisor, teacher, admin
        public string first_name { get; set; }
        public string last_name { get; set; }
        public string phone { get; set; }
        public DateTime created_at { get; set; }
        public bool is_active { get; set; }
        public DateTime? last_login { get; set; }
        public string profile_image { get; set; }
    }
}