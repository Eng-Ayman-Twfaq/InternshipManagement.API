using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Evaluations;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class EvaluationsController : ControllerBase
    {
        private readonly IEvaluationService _evaluationService;
        private readonly IInternshipService _internshipService;

        public EvaluationsController(IEvaluationService evaluationService, IInternshipService internshipService)
        {
            _evaluationService = evaluationService;
            _internshipService = internshipService;
        }

        /// <summary>
        /// إنشاء تقييم جديد لموقع التدريب
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "supervisor")]
        public async Task<IActionResult> CreateEvaluation([FromBody] CreateEvaluationDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var evaluation = await _evaluationService.CreateEvaluationAsync(createDto, User);
                return CreatedAtAction(nameof(GetEvaluationById), new { id = evaluation.evaluation_id }, evaluation);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء التقييم", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقييم مع التفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetEvaluationById(int id)
        {
            try
            {
                var evaluation = await _evaluationService.GetEvaluationByIdAsync(id, User);
                return Ok(evaluation);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقييم", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقييمات تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetEvaluationsForInternship(int internshipId)
        {
            try
            {
                var evaluations = await _evaluationService.GetEvaluationsForInternshipAsync(internshipId, User);
                return Ok(new { count = evaluations.Count, data = evaluations });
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقييمات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقييمات الطالب الحالي
        /// </summary>
        [HttpGet("my-evaluations")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMyEvaluations()
        {
            try
            {
                var studentId = User.GetUserId();
                var evaluations = await _evaluationService.GetEvaluationsForStudentAsync(studentId, User);
                return Ok(new { count = evaluations.Count, data = evaluations });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات التقييمات", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على تقييمات طالب محدد (للمدرسين والمشرفين)
        /// </summary>
        [HttpGet("student/{studentId}")]
        [Authorize(Roles = "teacher,supervisor")]
        public async Task<IActionResult> GetStudentEvaluations(int studentId)
        {
            try
            {
                var evaluations = await _evaluationService.GetEvaluationsForStudentAsync(studentId, User);
                return Ok(new { count = evaluations.Count, data = evaluations });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات تقييمات الطالب", details = ex.Message });
            }
        }
    }
}