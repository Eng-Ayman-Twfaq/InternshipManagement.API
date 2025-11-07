using Microsoft.AspNetCore.Mvc;
using InternshipManagement.API.Data.Context;
using System.Collections.Generic;
using InternshipManagement.API.Data.Entities;

namespace InternshipManagement.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class HealthController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public HealthController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Get()
        {
            // التحقق من الاتصال
            bool isConnected = _context.CheckDatabaseConnection();
            
            if (!isConnected)
            {
                return StatusCode(503, new {
                    status = "unhealthy",
                    database = "connection failed",
                    message = "Could not connect to database. Check your connection string and MySQL server status."
                });
            }

            // الحصول على بيانات تجريبية
            var students = _context.GetStudents();
            
            return Ok(new {
                status = "healthy",
                database = "connected",
                timestamp = System.DateTime.UtcNow,
                studentsCount = students.Count,
                sampleData = students.Count > 0 ? new {
                    firstName = students[0].User.FirstName,
                    lastName = students[0].User.LastName,
                    major = students[0].Major
                } : null
            });
        }

        [HttpGet("user/{id}")]
        public IActionResult GetUser(int id)
        {
            var user = _context.GetUserById(id);
            
            if (user == null)
            {
                return NotFound(new { message = $"User with ID {id} not found" });
            }
            
            return Ok(new {
                user.UserId,
                user.FirstName,
                user.LastName,
                user.Email,
                user.UserType,
                user.Phone,
                user.IsActive
            });
        }
    }
}