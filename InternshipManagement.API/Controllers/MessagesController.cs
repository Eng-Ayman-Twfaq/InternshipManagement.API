using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Messages;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MessagesController : ControllerBase
    {
        private readonly IMessageService _messageService;
        private readonly IUserService _userService;

        public MessagesController(IMessageService messageService, IUserService userService)
        {
            _messageService = messageService;
            _userService = userService;
        }

        /// <summary>
        /// إرسال رسالة جديدة
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateMessage([FromBody] CreateMessageDto createDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var message = await _messageService.CreateMessageAsync(createDto, User);
                return CreatedAtAction(nameof(GetMessageById), new { id = message.message_id }, message);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء إرسال الرسالة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على رسالة مع التفاصيل
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetMessageById(int id)
        {
            try
            {
                var message = await _messageService.GetMessageByIdAsync(id, User);
                return Ok(message);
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب بيانات الرسالة", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على جميع الرسائل للمستخدم الحالي
        /// </summary>
        [HttpGet("inbox")]
        public async Task<IActionResult> GetMessages([FromQuery] bool includeRead = false)
        {
            try
            {
                var userId = User.GetUserId();
                var messages = await _messageService.GetMessagesForUserAsync(userId, User, includeRead);
                return Ok(new { count = messages.Count, data = messages });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب الرسائل", details = ex.Message });
            }
        }

        /// <summary>
        /// الحصول على رسائل تدريب معين
        /// </summary>
        [HttpGet("internship/{internshipId}")]
        public async Task<IActionResult> GetMessagesForInternship(int internshipId)
        {
            try
            {
                var messages = await _messageService.GetMessagesForInternshipAsync(internshipId, User);
                return Ok(new { count = messages.Count, data = messages });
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
                return StatusCode(500, new { message = "حدث خطأ أثناء جلب رسائل التدريب", details = ex.Message });
            }
        }

        /// <summary>
        /// تعليم الرسالة كمقروءة
        /// </summary>
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkMessageAsRead(int id)
        {
            try
            {
                bool success = await _messageService.MarkMessageAsReadAsync(id, User);
                if (!success)
                {
                    return NotFound(new { message = $"الرسالة ذات المعرف {id} غير موجودة" });
                }
                return Ok(new { message = "تم تعليم الرسالة كمقروءة بنجاح" });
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
                return StatusCode(500, new { message = "حدث خطأ أثناء تحديث حالة الرسالة", details = ex.Message });
            }
        }
    }
}