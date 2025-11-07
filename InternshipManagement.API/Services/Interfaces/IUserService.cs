using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Responses;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IUserService
    {
        // Basic User Operations
        Task<AppUser> GetUserByIdAsync(int id);
        Task<AppUser> GetUserByEmailAsync(string email);
        Task<UserDto> GetUserProfileAsync(int id);

        // Role-specific Operations
        Task<List<StudentProfileDto>> GetAllStudentsAsync();
        Task<List<TeacherProfileDto>> GetAllTeachersAsync();
        Task<List<SupervisorProfileDto>> GetAllSupervisorsAsync();

        Task<StudentProfileDto> GetStudentProfileAsync(int id);
        Task<TeacherProfileDto> GetTeacherProfileAsync(int id);
        Task<SupervisorProfileDto> GetSupervisorProfileAsync(int id);

        // Update Operations
        Task<bool> UpdateUserAsync(int id, UserUpdateDto updateDto);
        Task<bool> DeactivateUserAsync(int id);
        Task<bool> ActivateUserAsync(int id);

        // Search Operations
        Task<List<UserDto>> SearchUsersAsync(string searchTerm, string role = null);

        // Statistics
        Task<object> GetUserStatisticsAsync();
    }
}