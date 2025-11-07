using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Settings;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SettingsController : ControllerBase
    {
        private readonly ISystemSettingService _systemSettingService;

        public SettingsController(ISystemSettingService systemSettingService)
        {
            _systemSettingService = systemSettingService;
        }

        /// <summary>
        /// الحصول على جميع الإعدادات
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetAllSettings([FromQuery] bool includePrivate = false)
        {
            try
            {
                // التحقق من الصلاحيات لإظهار الإعدادات الخاصة
                if (includePrivate && !User.IsInRole("admin"))
                {
                    return Forbid("ليس لديك صلاحية لعرض الإعدادات الخاصة");
                }

                var settings = await _systemSettingService.GetAllSettingsAsync(includePrivate);
                return Ok(new { count = settings.Count, data = settings });
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب الإعدادات", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// الحصول على إعداد معين
        /// </summary>
        [HttpGet("{key}")]
        public async Task<IActionResult> GetSettingByKey(string key)
        {
            try
            {
                var setting = await _systemSettingService.GetSettingByKeyAsync(key);
                if (setting == null)
                {
                    return NotFound(new { message = $"الإعداد ذو المفتاح {key} غير موجود" });
                }
                
                // التحقق من عرض الإعدادات الخاصة
                if (!setting.is_public && !User.IsInRole("admin"))
                {
                    return Forbid("ليس لديك صلاحية لعرض هذا الإعداد");
                }
                
                return Ok(setting);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء جلب بيانات الإعداد", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// تحديث إعداد
        /// </summary>
        [HttpPut("{key}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> UpdateSetting(string key, [FromBody] UpdateSettingDto updateDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            try
            {
                var userId = User.GetUserId();
                var setting = await _systemSettingService.UpdateSettingAsync(updateDto, userId);
                return Ok(setting);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء تحديث الإعداد", 
                    details = ex.Message 
                });
            }
        }

        /// <summary>
        /// حذف إعداد
        /// </summary>
        [HttpDelete("{key}")]
        [Authorize(Roles = "admin")]
        public async Task<IActionResult> DeleteSetting(string key)
        {
            try
            {
                var userId = User.GetUserId();
                bool success = await _systemSettingService.DeleteSettingAsync(key, userId);
                if (!success)
                {
                    return NotFound(new { message = $"الإعداد ذو المفتاح {key} غير موجود" });
                }
                return Ok(new { message = "تم حذف الإعداد بنجاح" });
            }
            catch (UnauthorizedAccessException ex)
            {
                return Forbid(ex.Message);
            }
            catch (System.Exception ex)
            {
                return StatusCode(500, new { 
                    message = "حدث خطأ أثناء حذف الإعداد", 
                    details = ex.Message 
                });
            }
        }
    }
}