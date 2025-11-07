using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class NotificationsController : ControllerBase
    {
        private readonly INotificationService _notificationService;

        public NotificationsController(INotificationService notificationService)
        {
            _notificationService = notificationService;
        }

        /// <summary>
        /// الحصول على جميع الإشعارات للمستخدم الحالي
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetNotifications([FromQuery] bool includeRead = false)
        {
            try
            {
                var userId = User.GetUserId();
                var notifications = await _notificationService.GetNotificationsForUserAsync(userId, includeRead);
                var unreadCount = await _notificationService.GetUnreadNotificationsCountAsync(userId);
                
                return Ok(new {
                    unreadCount,
                    count = notifications.Count,
                    data = notifications
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب الإشعارات", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على إشعار معين
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetNotificationById(int id)
        {
            try
            {
                var userId = User.GetUserId();
                var notification = await _notificationService.GetNotificationByIdAsync(id, userId);
                return Ok(notification);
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
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات الإشعار", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// تعليم الإشعار كمقروء
        /// </summary>
        [HttpPatch("{id}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(int id)
        {
            try
            {
                var userId = User.GetUserId();
                bool success = await _notificationService.MarkNotificationAsReadAsync(id, userId);
                if (!success)
                {
                    return NotFound(new { message = $"الإشعار ذو المعرف {id} غير موجود" });
                }
                return Ok(new { message = "تم تعليم الإشعار كمقروء بنجاح" });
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
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء تحديث حالة الإشعار", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على عدد الإشعارات غير المقروءة
        /// </summary>
        [HttpGet("unread-count")]
        public async Task<IActionResult> GetUnreadNotificationsCount()
        {
            try
            {
                var userId = User.GetUserId();
                var count = await _notificationService.GetUnreadNotificationsCountAsync(userId);
                return Ok(new { count });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب عدد الإشعارات غير المقروءة", 
                    details = ex.Message 
                });
            }
        }
    }
}