using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Settings;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class SystemSettingService : ISystemSettingService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public SystemSettingService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<SystemSetting> GetSettingByKeyAsync(string key)
        {
            return await _context.GetSettingByKeyAsync(key);
        }

        public async Task<List<SystemSetting>> GetAllSettingsAsync(bool includePrivate = false)
        {
            return await _context.GetAllSettingsAsync(includePrivate);
        }

        public async Task<SystemSetting> UpdateSettingAsync(UpdateSettingDto updateDto, int userId)
        {
            // 1. التحقق من الصلاحيات (فقط المسؤولون يمكنهم تحديث الإعدادات)
            var user = await _context.GetUserByIdAsync(userId);
            if (user == null || user.user_type != "admin")
                throw new UnauthorizedAccessException("فقط المسؤولون يمكنهم تحديث الإعدادات");

            // 2. الحصول على الإعداد الحالي
            var setting = await _context.GetSettingByKeyAsync(updateDto.SettingKey);
            
            if (setting == null)
            {
                // 3. إنشاء إعداد جديد إذا لم يكن موجودًا
                setting = new SystemSetting
                {
                    setting_key = updateDto.SettingKey,
                    setting_value = updateDto.SettingValue,
                    setting_description = updateDto.SettingDescription,
                    data_type = updateDto.DataType,
                    is_public = updateDto.IsPublic,
                    updated_by = userId,
                    updated_at = System.DateTime.UtcNow
                };
                
                return await _context.AddSettingAsync(setting);
            }
            else
            {
                // 4. تحديث الإعداد الحالي
                setting.setting_value = updateDto.SettingValue;
                setting.setting_description = updateDto.SettingDescription;
                setting.data_type = updateDto.DataType;
                setting.is_public = updateDto.IsPublic;
                setting.updated_by = userId;
                setting.updated_at = System.DateTime.UtcNow;
                
                return await _context.UpdateSettingAsync(setting);
            }
        }

        public async Task<bool> DeleteSettingAsync(string key, int userId)
        {
            // 1. التحقق من الصلاحيات (فقط المسؤولون يمكنهم حذف الإعدادات)
            var user = await _context.GetUserByIdAsync(userId);
            if (user == null || user.user_type != "admin")
                throw new UnauthorizedAccessException("فقط المسؤولون يمكنهم حذف الإعدادات");

            return await _context.DeleteSettingAsync(key);
        }
    }
}