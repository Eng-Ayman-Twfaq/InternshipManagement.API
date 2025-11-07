namespace InternshipManagement.API.DTOs.Requests.Reports
{
    public class SubmitReportDto
    {
        public int ReportId { get; set; }
        public string Status { get; set; } // submitted, under_review, approved, needs_revision
        public string TeacherFeedback { get; set; }
        public string SupervisorFeedback { get; set; }
        public decimal? Grade { get; set; }
    }
}