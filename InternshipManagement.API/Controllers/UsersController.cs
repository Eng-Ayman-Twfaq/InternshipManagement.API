using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;
        private readonly INotificationService _notificationService;

        public UsersController(IUserService userService, INotificationService notificationService)
        {
            _userService = userService;
            _notificationService = notificationService;
        }

        /// <summary>
        /// الحصول على جميع الطلاب النشطين
        /// </summary>
        [HttpGet("students")]
        [Authorize(Roles = "admin,teacher,supervisor")]
        public async Task<IActionResult> GetStudents()
        {
            try
            {
                var students = await _userService.GetAllStudentsAsync();
                return Ok(new { 
                    count = students.Count, 
                    data = students 
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات الطلاب", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على جميع المدرسين
        /// </summary>
        [HttpGet("teachers")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetTeachers()
        {
            try
            {
                var teachers = await _userService.GetAllTeachersAsync();
                return Ok(new { 
                    count = teachers.Count, 
                    data = teachers 
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات المدرسين", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على جميع مشرفي المواقع
        /// </summary>
        [HttpGet("supervisors")]
        [Authorize(Roles = "admin,teacher")]
        public async Task<IActionResult> GetSupervisors()
        {
            try
            {
                var supervisors = await _userService.GetAllSupervisorsAsync();
                return Ok(new { 
                    count = supervisors.Count, 
                    data = supervisors 
                });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات مشرفي المواقع", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على المستخدم الحالي
        /// </summary>
        [HttpGet("profile")]
        public async Task<IActionResult> GetCurrentUserProfile()
        {
            try
            {
                var userId = User.GetUserId();
                var user = await _userService.GetUserByIdAsync(userId);
                if (user == null)
                {
                    return NotFound(new { message = "المستخدم غير موجود" });
                }

                var response = new
                {
                    user.user_id,
                    user.username,
                    user.email,
                    user.first_name,
                    user.last_name,
                    user.phone,
                    user.user_type,
                    user.created_at,
                    user.last_login,
                    user.profile_image
                };

                return Ok(response);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات الملف الشخصي", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على ملف الطالب الكامل
        /// </summary>
        [HttpGet("students/{studentId}")]
        [Authorize(Roles = "admin,teacher,supervisor")]
        public async Task<IActionResult> GetStudentProfile(int studentId)
        {
            try
            {
                var student = await _userService.GetStudentProfileAsync(studentId);
                if (student == null)
                {
                    return NotFound(new { message = $"الطالب ذو المعرف {studentId} غير موجود" });
                }
                return Ok(student);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات الطالب", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على ملف المدرس الكامل
        /// </summary>
        [HttpGet("teachers/{teacherId}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> GetTeacherProfile(int teacherId)
        {
            try
            {
                var teacher = await _userService.GetTeacherProfileAsync(teacherId);
                if (teacher == null)
                {
                    return NotFound(new { message = $"المدرس ذو المعرف {teacherId} غير موجود" });
                }
                return Ok(teacher);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات المدرس", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على ملف مشرف الموقع الكامل
        /// </summary>
        [HttpGet("supervisors/{supervisorId}")]
        [Authorize(Roles = "admin,teacher")]
        public async Task<IActionResult> GetSupervisorProfile(int supervisorId)
        {
            try
            {
                var supervisor = await _userService.GetSupervisorProfileAsync(supervisorId);
                if (supervisor == null)
                {
                    return NotFound(new { message = $"مشرف الموقع ذو المعرف {supervisorId} غير موجود" });
                }
                return Ok(supervisor);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات مشرف الموقع", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على الإشعارات غير المقروءة للمستخدم الحالي
        /// </summary>
        [HttpGet("notifications/unread")]
        public async Task<IActionResult> GetUnreadNotifications()
        {
            try
            {
                var userId = User.GetUserId();
                var notifications = await _notificationService.GetNotificationsForUserAsync(userId, false);
                var unreadCount = await _notificationService.GetUnreadNotificationsCountAsync(userId);
                
                return Ok(new {
                    unreadCount,
                    notifications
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
        /// تعليم الإشعار كمقروء
        /// </summary>
        [HttpPatch("notifications/{notificationId}/read")]
        public async Task<IActionResult> MarkNotificationAsRead(int notificationId)
        {
            try
            {
                var userId = User.GetUserId();
                bool success = await _notificationService.MarkNotificationAsReadAsync(notificationId, userId);
                
                if (!success)
                {
                    return NotFound(new { message = $"الإشعار ذو المعرف {notificationId} غير موجود" });
                }
                
                return Ok(new { message = "تم تعليم الإشعار كمقروء بنجاح" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء تحديث حالة الإشعار", 
                    details = ex.Message 
                });
            }
        }
    }
}