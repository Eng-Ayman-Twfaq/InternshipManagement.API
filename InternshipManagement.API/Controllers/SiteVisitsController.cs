using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Visits;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SiteVisitsController : ControllerBase
    {
        private readonly ISiteVisitService _siteVisitService;
        private readonly IInternshipService _internshipService;

        public SiteVisitsController(ISiteVisitService siteVisitService, IInternshipService internshipService)
        {
            _siteVisitService = siteVisitService;
            _internshipService = internshipService;
        }

        /// <summary>
        /// إنشاء زيارة موقع جديدة
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "teacher")]
        public async Task<IActionResult> CreateSiteVisit([FromBody] CreateSiteVisitDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var visit = await _siteVisitService.CreateSiteVisitAsync(createDto, User);
                return CreatedAtAction(nameof(GetVisitById), new { id = visit.visit_id }, visit);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء زيارة الموقع", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على زيارة مع التفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetVisitById(int id)
        {
            try
            {
                var visit = await _siteVisitService.GetVisitByIdAsync(id, User);
                return Ok(visit);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات الزيارة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على زيارات تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetVisitsForInternship(int internshipId)
        {
            try
            {
                var visits = await _siteVisitService.GetVisitsForInternshipAsync(internshipId, User);
                return Ok(new { count = visits.Count, data = visits });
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات الزيارات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على زيارات الطالب الحالي
        /// </summary>
        [HttpGet("my-visits")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMyVisits()
        {
            try
            {
                var studentId = User.GetUserId();
                var visits = await _siteVisitService.GetVisitsForStudentAsync(studentId, User);
                return Ok(new { count = visits.Count, data = visits });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات الزيارات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على زيارات طالب محدد (للمدرسين والمشرفين)
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Roles = "teacher,supervisor")]
        public async Task<IActionResult> GetStudentVisits(int studentId)
        {
            try
            {
                var visits = await _siteVisitService.GetVisitsForStudentAsync(studentId, User);
                return Ok(new { count = visits.Count, data = visits });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات زيارات الطالب", details = ex.Message });
            }
        }
    }
}