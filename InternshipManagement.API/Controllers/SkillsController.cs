using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Skills;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SkillsController : ControllerBase
    {
        private readonly ISkillService _skillService;

        public SkillsController(ISkillService skillService)
        {
            _skillService = skillService;
        }

        /// <summary>
        /// إنشاء مهارة جديدة
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> CreateSkill([FromBody] CreateSkillDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var skill = await _skillService.CreateSkillAsync(createDto);
                return CreatedAtAction(nameof(GetSkillById), new { id = skill.skill_id }, skill);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء المهارة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهارة بالتفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSkillById(int id)
        {
            try
            {
                var skill = await _skillService.GetSkillByIdAsync(id);
                if (skill == null)
                    return NotFound(new { message = $"المهارة ذات المعرف {id} غير موجودة" });
                
                return Ok(skill);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المهارة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على جميع المهارات
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllSkills([FromQuery] string category = null)
        {
            try
            {
                var skills = await _skillService.GetAllSkillsAsync(category);
                return Ok(new { count = skills.Count, data = skills });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب قائمة المهارات", details = ex.Message });
            }
        }

        /// <summary>
        /// إضافة مهارة لتدريب معين
        /// </summary>
        [HttpPost("internship")]
        public async Task<IActionResult> AddSkillToInternship([FromBody] AddInternshipSkillDto addDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized(new { message = "لم يتم التعرف على المستخدم" });
                }

                var internshipSkill = await _skillService.AddSkillToInternshipAsync(addDto, Convert.ToInt32(userId));
                return CreatedAtAction(nameof(GetSkillsForInternship), new { internshipId = addDto.InternshipId }, internshipSkill);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إضافة المهارة للتدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهارات تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetSkillsForInternship(int internshipId)
        {
            try
            {
                var skills = await _skillService.GetSkillsForInternshipAsync(internshipId);
                return Ok(new { count = skills.Count, data = skills });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب مهارات التدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهارات الطالب الحالي
        /// </summary>
        [HttpGet("my-skills")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMySkills()
        {
            try
            {
                var userId = User.GetUserId();
                var skills = await _skillService.GetSkillsForStudentAsync(userId);
                return Ok(new { count = skills.Count, data = skills });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب مهارات الطالب", details = ex.Message });
            }
        }
    }
}