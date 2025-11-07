using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.Services.Interfaces;

namespace InternshipManagement.API.Services
{
    public class UserService 
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User> GetUserByIdAsync(int userId)
        {
            return await _context.GetUserByIdAsync(userId);
        }

        public async Task<User> GetUserByEmailAsync(string email)
        {
            return await _context.GetUserByEmailAsync(email);
        }

        public async Task<bool> IsEmailExistsAsync(string email)
        {
            return await _context.IsEmailExistsAsync(email);
        }

        public async Task<List<StudentProfile>> GetAllStudentsAsync()
        {
            return await _context.GetStudentsAsync();
        }

        public async Task<List<TeacherProfile>> GetAllTeachersAsync()
        {
            return await _context.GetTeachersAsync();
        }

        public async Task<List<SiteSupervisorProfile>> GetAllSupervisorsAsync()
        {
            return await _context.GetSupervisorsAsync();
        }

        public async Task<StudentProfile> GetStudentProfileAsync(int studentId)
        {
            return await _context.GetStudentProfileWithUserAsync(studentId);
        }

        public async Task<TeacherProfile> GetTeacherProfileAsync(int teacherId)
        {
            return await _context.GetTeacherProfileWithUserAsync(teacherId);
        }

        public async Task<SiteSupervisorProfile> GetSupervisorProfileAsync(int supervisorId)
        {
            return await _context.GetSupervisorProfileWithUserAsync(supervisorId);
        }
    }
}