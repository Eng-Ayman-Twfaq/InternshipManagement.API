using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Reports;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ReportsController : ControllerBase
    {
        private readonly IReportService _reportService;
        private readonly IInternshipService _internshipService;

        public ReportsController(IReportService reportService, IInternshipService internshipService)
        {
            _reportService = reportService;
            _internshipService = internshipService;
        }

        /// <summary>
        /// إنشاء تقرير جديد
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> CreateReport([FromBody] CreateReportDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var report = await _reportService.CreateReportAsync(createDto, User);
                return CreatedAtAction(nameof(GetReportById), new { id = report.report_id }, report);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء التقرير", details = ex.Message });
            }
        }

        /// <summary>
        /// تقديم/تحديث التقرير
        /// </summary>
        [HttpPatch("{id}/submit")]
        public async Task<IActionResult> SubmitReport(int id, [FromBody] SubmitReportDto submitDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var report = await _reportService.SubmitReportAsync(submitDto, User);
                return Ok(report);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث التقرير", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقرير مع التفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetReportById(int id)
        {
            try
            {
                var report = await _reportService.GetReportByIdAsync(id, User);
                return Ok(report);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقرير", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقارير تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetReportsForInternship(int internshipId)
        {
            try
            {
                var reports = await _reportService.GetReportsForInternshipAsync(internshipId, User);
                return Ok(new { count = reports.Count, data = reports });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقارير", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقارير الطالب الحالي
        /// </summary>
        [HttpGet("my-reports")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMyReports([FromQuery] string reportType = null, [FromQuery] string status = null)
        {
            try
            {
                var studentId = User.GetUserId();
                var reports = await _reportService.GetReportsForStudentAsync(studentId, reportType, status);
                return Ok(new { count = reports.Count, data = reports });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقارير", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقارير طالب محدد (للمدرسين والمشرفين)
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Roles = "teacher,supervisor")]
        public async Task<IActionResult> GetStudentReports(int studentId, [FromQuery] string reportType = null, [FromQuery] string status = null)
        {
            try
            {
                var reports = await _reportService.GetReportsForStudentAsync(studentId, reportType, status);
                return Ok(new { count = reports.Count, data = reports });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات تقارير الطالب", details = ex.Message });
            }
        }
    }
}