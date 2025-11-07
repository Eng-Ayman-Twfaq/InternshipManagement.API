namespace InternshipManagement.API.Data.Entities
{
    public class InternshipSkill
    {
        public int internship_id { get; set; }
        public int skill_id { get; set; }
        public string proficiency_level { get; set; } // beginner, intermediate, advanced
        public bool verified_by_supervisor { get; set; }
        public bool verified_by_teacher { get; set; }
        public string notes { get; set; }
    }
}