using System;
using System.ComponentModel.DataAnnotations;

namespace InternshipManagement.API.DTOs.Requests.Reports
{
    public class CreateReportDto
    {
        [Required(ErrorMessage = "التدريب مطلوب")]
        public int InternshipId { get; set; }

        public int? TaskId { get; set; }

        [Required(ErrorMessage = "عنوان التقرير مطلوب")]
        [StringLength(200, ErrorMessage = "عنوان التقرير لا يمكن أن يزيد عن 200 حرف")]
        public string ReportTitle { get; set; }

        public string ReportDescription { get; set; }

        [Required(ErrorMessage = "نوع التقرير مطلوب")]
        [RegularExpression("^(weekly|monthly|final|task)$", ErrorMessage = "نوع التقرير غير صالح")]
        public string ReportType { get; set; }

        public string ReportPeriod { get; set; }
    }
}