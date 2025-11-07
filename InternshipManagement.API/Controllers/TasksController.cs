using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Tasks;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly ITaskService _taskService;
        private readonly IInternshipService _internshipService;

        public TasksController(ITaskService taskService, IInternshipService internshipService)
        {
            _taskService = taskService;
            _internshipService = internshipService;
        }

        /// <summary>
        /// إنشاء مهمة جديدة
        /// </summary>
        [HttpPost]
        [Authorize(Roles = "supervisor")]
        public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var task = await _taskService.CreateTaskAsync(createDto, User);
                return CreatedAtAction(nameof(GetTaskById), new { id = task.task_id }, task);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إنشاء المهمة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهمة بالتفصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetTaskById(int id)
        {
            try
            {
                var task = await _taskService.GetTaskByIdAsync(id, User);
                if (task == null)
                    return NotFound(new { message = $"المهمة ذات المعرف {id} غير موجودة أو ليس لديك صلاحية لعرضها" });
                
                return Ok(task);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المهمة", details = ex.Message });
            }
        }

        /// <summary>
        /// تحديث حالة المهمة والتعليقات
        /// </summary>
        [HttpPatch("{id}")]
        public async Task<IActionResult> UpdateTaskStatus(int id, [FromBody] UpdateTaskStatusDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var updatedTask = await _taskService.UpdateTaskStatusAsync(id, updateDto, User);
                return Ok(updatedTask);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث المهمة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهام تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetTasksForInternship(int internshipId)
        {
            try
            {
                var tasks = await _taskService.GetTasksForInternshipAsync(internshipId, User);
                return Ok(new { count = tasks.Count, data = tasks });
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المهام", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهام الطالب الحالي
        /// </summary>
        [HttpGet("my-tasks")]
        [Authorize(Roles = "student")]
        public async Task<IActionResult> GetMyTasks([FromQuery] string status = null)
        {
            try
            {
                var studentId = User.GetUserId();
                var tasks = await _taskService.GetTasksForStudentAsync(studentId, status);
                return Ok(new { count = tasks.Count, data = tasks });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المهام", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على مهام المشرف الحالي
        /// </summary>
        [HttpGet("my-supervised-tasks")]
        [Authorize(Roles = "supervisor")]
        public async Task<IActionResult> GetMySupervisedTasks([FromQuery] string status = null)
        {
            try
            {
                var supervisorId = User.GetUserId();
                var tasks = await _taskService.GetTasksForSupervisorAsync(supervisorId, status);
                return Ok(new { count = tasks.Count, data = tasks });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات المهام", details = ex.Message });
            }
        }
    }
}