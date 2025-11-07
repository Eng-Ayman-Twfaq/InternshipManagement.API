using System;

namespace InternshipManagement.API.Data.Entities
{
    public class SiteEvaluation
    {
        public int evaluation_id { get; set; }
        public int internship_id { get; set; }
        public int supervisor_id { get; set; }
        public DateTime evaluation_date { get; set; }
        public int? professionalism_score { get; set; }
        public int? technical_skills_score { get; set; }
        public int? communication_score { get; set; }
        public int? teamwork_score { get; set; }
        public int? problem_solving_score { get; set; }
        public int? attendance_score { get; set; }
        public decimal? overall_score { get; set; }
        public string strengths { get; set; }
        public string areas_for_improvement { get; set; }
        public string final_comments { get; set; }
        public string recommendation { get; set; } // excellent, good, satisfactory, needs_improvement
        public bool is_final { get; set; }
    }
}