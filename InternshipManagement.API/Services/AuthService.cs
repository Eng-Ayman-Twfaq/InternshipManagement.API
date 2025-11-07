using System;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Auth;
using InternshipManagement.API.DTOs.Requests.Users;
using InternshipManagement.API.Services.Interfaces;
using InternshipManagement.API.Helpers;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace InternshipManagement.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AuthService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto request)
        {
            // 1. الحصول على المستخدم حسب البريد الإلكتروني
            var user = await _context.GetUserByEmailAsync(request.Email);
            
            if (user == null || !PasswordHasher.VerifyPassword(request.Password, user.password_hash))
            {
                throw new UnauthorizedAccessException("بيانات الاعتماد غير صحيحة");
            }

            // 2. التحقق من حالة الحساب
            if (!user.is_active)
            {
                throw new UnauthorizedAccessException("الحساب غير نشط. يرجى التواصل مع المسؤول");
            }

            // 3. تحديث تاريخ آخر تسجيل دخول
            await _context.UpdateLastLoginAsync(user.user_id);

            // 4. إنشاء الرمز المميز
            return GenerateJwtToken(user);
        }

        public async Task<TokenResponseDto> RegisterStudentAsync(StudentRegistrationDto request)
        {
            return await RegisterUserAsync(request, "student", async (userId) => 
            {
                var studentProfile = new StudentProfile
                {
                    student_id = userId,
                    student_number = request.StudentNumber,
                    major = request.Major,
                    academic_year = request.AcademicYear,
                    department = request.Department,
                    gpa = request.Gpa
                };

                if (!string.IsNullOrEmpty(request.EnrollmentDate))
                {
                    studentProfile.enrollment_date = DateTime.Parse(request.EnrollmentDate);
                }
                
                if (!string.IsNullOrEmpty(request.ExpectedGraduation))
                {
                    studentProfile.expected_graduation = DateTime.Parse(request.ExpectedGraduation);
                }

                return await _context.AddStudentProfileAsync(studentProfile);
            });
        }

        private Task<TokenResponseDto> RegisterUserAsync(StudentRegistrationDto request, string v, Func<int, Task<bool>> p)
        {
            throw new NotImplementedException();
        }

        public async Task<TokenResponseDto> RegisterTeacherAsync(TeacherRegistrationDto request)
        {
            return await RegisterUserAsync(request, "teacher", async (userId) => 
            {
                var teacherProfile = new TeacherProfile
                {
                    teacher_id = userId,
                    employee_id = request.EmployeeId,
                    specialization = request.Specialization,
                    department = request.Department,
                    office_location = request.OfficeLocation,
                    office_hours = request.OfficeHours,
                    academic_rank = request.AcademicRank
                };

                return await _context.AddTeacherProfileAsync(teacherProfile);
            });
        }

        private Task<TokenResponseDto> RegisterUserAsync(TeacherRegistrationDto request, string v, Func<int, Task<bool>> p)
        {
            throw new NotImplementedException();
        }

        public async Task<TokenResponseDto> RegisterSupervisorAsync(SupervisorRegistrationDto request)
        {
            return await RegisterUserAsync(request, "supervisor", async (userId) => 
            {
                var supervisorProfile = new SiteSupervisorProfile
                {
                    supervisor_id = userId,
                    company_name = request.CompanyName,
                    position = request.Position,
                    department = request.Department,
                    company_address = request.CompanyAddress,
                    company_phone = request.CompanyPhone,
                    company_email = request.CompanyEmail,
                    company_website = request.CompanyWebsite,
                    years_of_experience = request.YearsOfExperience,
                    specialization = request.Specialization
                };

                return await _context.AddSiteSupervisorProfileAsync(supervisorProfile);
            });
        }

        private Task<TokenResponseDto> RegisterUserAsync(SupervisorRegistrationDto request, string v, Func<int, Task<bool>> p)
        {
            throw new NotImplementedException();
        }

        private async Task<TokenResponseDto> RegisterUserAsync(DTOs.Requests.Auth.RegisterRequestDto request, string userType, Func<int, Task<bool>> addProfileAsync)
        {
            // 1. التحقق من وجود البريد الإلكتروني
            if (await _context.IsEmailExistsAsync(request.Email))
            {
                throw new InvalidOperationException("البريد الإلكتروني موجود بالفعل");
            }

            // 2. إنشاء مستخدم جديد
            var user = new User
            {
                username = request.Email.Split('@')[0],
                email = request.Email,
                password_hash = PasswordHasher.HashPassword(request.Password),
                user_type = userType,
                first_name = request.FirstName,
                last_name = request.LastName,
                phone = request.Phone,
                is_active = true,
                created_at = DateTime.UtcNow
            };

            // 3. إضافة المستخدم إلى قاعدة البيانات
            var userId = await _context.AddUserAsync(user);
            if (userId <= 0)
            {
                throw new Exception("فشل في إنشاء المستخدم");
            }

            // 4. إضافة بيانات الملف الشخصي
            bool profileAdded = await addProfileAsync(userId);
            if (!profileAdded)
            {
                // في حالة فشل إضافة بيانات الملف الشخصي، قم بحذف المستخدم
                await _context.DeleteUserAsync(userId);
                throw new Exception($"فشل في إضافة بيانات {userType}");
            }

            // 5. الحصول على المستخدم الكامل مع بياناته
            user = await _context.GetUserByIdAsync(userId);
            return GenerateJwtToken(user);
        }

        public async Task<bool> LogoutAsync(int userId)
        {
            // يمكن تنفيذ منطق إلغاء الرمز أو إضافة المستخدم إلى قائمة الحظر
            return true;
        }

        private TokenResponseDto GenerateJwtToken(User user)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.ASCII.GetBytes(_configuration["JwtSettings:Key"] ?? "ThisIsASecretKeyForJWTAuthenticationInInternshipManagementSystem2025!@#");
            
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new Claim[]
                {
                    new Claim(ClaimTypes.NameIdentifier, user.user_id.ToString()),
                    new Claim(ClaimTypes.Email, user.email),
                    new Claim(ClaimTypes.GivenName, user.first_name),
                    new Claim(ClaimTypes.Surname, user.last_name),
                    new Claim(ClaimTypes.Role, user.user_type)
                }),
                Expires = DateTime.UtcNow.AddMinutes(60),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            var tokenString = tokenHandler.WriteToken(token);

            return new TokenResponseDto
            {
                AccessToken = tokenString,
                Expiration = token.ValidTo,
                TokenType = "Bearer",
                UserType = user.user_type,
                UserId = user.user_id,
                UserName = $"{user.first_name} {user.last_name}"
            };
        }

        public Task<TokenResponseDto> RegisterAsync(DTOs.Requests.Auth.RegisterRequestDto request)
        {
            throw new NotImplementedException();
        }

        public Task LoginRequestDto(LoginRequestDto request)
        {
            throw new NotImplementedException();
        }
    }
}