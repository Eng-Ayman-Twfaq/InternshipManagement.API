using System;

namespace InternshipManagement.API.Data.Entities
{
    public class SystemSetting
    {
        public int setting_id { get; set; }
        public string setting_key { get; set; }
        public string setting_value { get; set; }
        public string setting_description { get; set; }
        public string data_type { get; set; } // string, integer, boolean, json
        public bool is_public { get; set; }
        public int? updated_by { get; set; }
        public DateTime updated_at { get; set; }
    }
}