namespace InternshipManagement.API.Data.Entities
{
    public class SiteSupervisorProfile
    {
        public int supervisor_id { get; set; }
        public string company_name { get; set; }
        public string position { get; set; }
        public string department { get; set; }
        public string company_address { get; set; }
        public string company_phone { get; set; }
        public string company_email { get; set; }
        public string company_website { get; set; }
        public int? years_of_experience { get; set; }
        public string specialization { get; set; }
        
        // العلاقة مع المستخدم
        public User User { get; set; }
    }
}