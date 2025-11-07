using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Settings;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface ISystemSettingService
    {
        Task<SystemSetting> GetSettingByKeyAsync(string key);
        Task<List<SystemSetting>> GetAllSettingsAsync(bool includePrivate = false);
        Task<SystemSetting> UpdateSettingAsync(UpdateSettingDto updateDto, int userId);
        Task<bool> DeleteSettingAsync(string key, int userId);
    }
}