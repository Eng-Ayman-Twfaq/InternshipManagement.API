using System;

namespace InternshipManagement.API.Data.Entities
{
    public class SystemLog
    {
        public int log_id { get; set; }
        public int? user_id { get; set; }
        public string action_type { get; set; }
        public string action_description { get; set; }
        public string ip_address { get; set; }
        public string user_agent { get; set; }
        public DateTime timestamp { get; set; }
        public string affected_table { get; set; }
        public int? record_id { get; set; }
        public string old_values { get; set; }
        public string new_values { get; set; }
    }
}