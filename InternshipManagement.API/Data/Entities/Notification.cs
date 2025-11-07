using System;

namespace InternshipManagement.API.Data.Entities
{
    public class Notification
    {
        public int notification_id { get; set; }
        public int user_id { get; set; }
        public string notification_type { get; set; }
        public string notification_title { get; set; }
        public string notification_message { get; set; }
        public string related_entity_type { get; set; }
        public int? related_entity_id { get; set; }
        public bool is_read { get; set; }
        public DateTime created_at { get; set; }
        public string action_url { get; set; }
        public string priority { get; set; } // low, medium, high
    }
}