using System.Threading.Tasks;
using InternshipManagement.API.DTOs.Requests.Auth;
using InternshipManagement.API.DTOs.Requests.Users;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        /// <summary>
        /// تسجيل دخول مستخدم
        /// </summary>
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequestDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState.Values });
            }

            try
            {
                var token = await _authService.LoginAsync(request);
                return Ok(token);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الدخول", details = ex.Message });
            }
        }

        /// <summary>
        /// تسجيل طالب جديد
        /// </summary>
        [HttpPost("register/student")]
        public async Task<IActionResult> RegisterStudent([FromBody] StudentRegistrationDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState.Values });
            }

            try
            {
                var token = await _authService.RegisterStudentAsync(request);
                return Ok(new { 
                    message = "تم تسجيل الطالب بنجاح", 
                    token = token,
                    redirectUrl = "/student/dashboard"
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التسجيل", details = ex.Message });
            }
        }

        /// <summary>
        /// تسجيل مدرس جديد
        /// </summary>
        [HttpPost("register/teacher")]
        public async Task<IActionResult> RegisterTeacher([FromBody] TeacherRegistrationDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState.Values });
            }

            try
            {
                var token = await _authService.RegisterTeacherAsync(request);
                return Ok(new { 
                    message = "تم تسجيل المدرس بنجاح", 
                    token = token,
                    redirectUrl = "/teacher/dashboard"
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التسجيل", details = ex.Message });
            }
        }

        /// <summary>
        /// تسجيل مشرف موقع جديد
        /// </summary>
        [HttpPost("register/supervisor")]
        public async Task<IActionResult> RegisterSupervisor([FromBody] SupervisorRegistrationDto request)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(new { errors = ModelState.Values });
            }

            try
            {
                var token = await _authService.RegisterSupervisorAsync(request);
                return Ok(new { 
                    message = "تم تسجيل مشرف الموقع بنجاح", 
                    token = token,
                    redirectUrl = "/supervisor/dashboard"
                });
            }
            catch (System.InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء التسجيل", details = ex.Message });
            }
        }

        /// <summary>
        /// تسجيل خروج المستخدم
        /// </summary>
        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return BadRequest(new { message = "لم يتم العثور على معرف المستخدم" });
                }

                bool success = await _authService.LogoutAsync(Convert.ToInt32(userId));
                return Ok(new { message = success ? "تم تسجيل الخروج بنجاح" : "فشل في تسجيل الخروج" });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { message = "حدث خطأ أثناء تسجيل الخروج", details = ex.Message });
            }
        }
    }
}