using System;

namespace InternshipManagement.API.Data.Entities
{
    public class Message
    {
        public int message_id { get; set; }
        public int sender_id { get; set; }
        public int receiver_id { get; set; }
        public int? internship_id { get; set; }
        public string message_subject { get; set; }
        public string message_body { get; set; }
        public DateTime sent_date { get; set; }
        public bool is_read { get; set; }
        public DateTime? read_date { get; set; }
        public bool is_important { get; set; }
        public int? parent_message_id { get; set; }
    }
}