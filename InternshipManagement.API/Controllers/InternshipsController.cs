using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Internships;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class InternshipsController : ControllerBase
    {
        private readonly IInternshipService _internshipService;
        private readonly IUserService _userService;

        public InternshipsController(IInternshipService internshipService, IUserService userService)
        {
            _internshipService = internshipService;
            _userService = userService;
        }

        /// <summary>
        /// إنشاء تدريب جديد
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "admin,teacher")]
        public async Task<IActionResult> CreateInternship([FromBody] CreateInternshipDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = User.GetUserId();
                var internship = await _internshipService.CreateInternshipAsync(createDto, userId);
                return CreatedAtAction(nameof(GetInternshipById), new { id = internship.internship_id }, internship);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء التدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تدريب مع التفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetInternshipById(int id)
        {
            try
            {
                var internship = await _internshipService.GetInternshipDetailsAsync(id, User);
                return Ok(internship);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// تحديث حالة التدريب
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateInternshipStatus(int id, [FromBody] UpdateInternshipStatusDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedInternship = await _internshipService.UpdateInternshipStatusAsync(id, updateDto, User);
                return Ok(updatedInternship);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث حالة التدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على التدريبات الخاصة بالطالب الحالي
        /// </summary>
        [HttpGet("my-internships")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMyInternships()
        {
            try
            {
                var studentId = User.GetUserId();
                var internships = await _internshipService.GetInternshipsForStudentAsync(studentId);
                return Ok(new { count = internships.Count, data = internships });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التدريبات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على التدريبات التي أشرف عليها المدرس الحالي
        /// </summary>
        [HttpGet("my-supervised")]
        [Authorize(Roles = "teacher")]
        public async Task<IActionResult> GetMySupervisedInternships()
        {
            try
            {
                var teacherId = User.GetUserId();
                var internships = await _internshipService.GetInternshipsForTeacherAsync(teacherId);
                return Ok(new { count = internships.Count, data = internships });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التدريبات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على التدريبات التي أشرف عليها مشرف الموقع الحالي
        /// </summary>
        [HttpGet("my-supervised-by-site")]
        [Authorize(Roles = "supervisor")]
        public async Task<IActionResult> GetMySupervisedBySiteInternships()
        {
            try
            {
                var supervisorId = User.GetUserId();
                var internships = await _internshipService.GetInternshipsForSupervisorAsync(supervisorId);
                return Ok(new { count = internships.Count, data = internships });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التدريبات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على جميع التدريبات (للمسؤولين فقط)
        /// </summary>
        [HttpGet("all")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetAllInternships()
        {
            try
            {
                var internships = await _internshipService.GetInternshipsForTeacherAsync(0); // 0 للحصول على الكل
                return Ok(new { count = internships.Count, data = internships });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التدريبات", details = ex.Message });
            }
        }
    }
}