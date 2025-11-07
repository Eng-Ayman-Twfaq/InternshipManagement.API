//using InternshipManagement.API.Data.Context;
//using InternshipManagement.API.Data.Entities;
//using InternshipManagement.API.Services.Interfaces;
//using Microsoft.EntityFrameworkCore;
//using System.Threading.Tasks;

//namespace InternshipManagement.API.Services.Implementations
//{
//    public class UserService : IUserService
//    {
//        private readonly ApplicationDbContext _context;

//        public UserService(ApplicationDbContext context)
//        {
//            _context = context;
//        }

//        public async Task<AppUser> GetUserByIdAsync(int userId)
//        {
//            return await _context.Users
//                .Include(u => u.StudentProfile)
//                .Include(u => u.TeacherProfile)
//                .Include(u => u.SiteSupervisorProfile)
//                .FirstOrDefaultAsync(u => u.Id == userId);
//        }

//        public async Task<AppUser> GetUserByEmailAsync(string email)
//        {
//            return await _context.Users
//                .Include(u => u.StudentProfile)
//                .Include(u => u.TeacherProfile)
//                .Include(u => u.SiteSupervisorProfile)
//                .FirstOrDefaultAsync(u => u.Email == email);
//        }

//        public async Task<bool> IsEmailExistsAsync(string email)
//        {
//            return await _context.Users.AnyAsync(u => u.Email == email);
//        }
//    }
//}