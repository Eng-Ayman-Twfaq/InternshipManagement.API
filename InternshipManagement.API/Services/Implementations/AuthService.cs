//using System;
//using System.IdentityModel.Tokens.Jwt;
//using System.Security.Claims;
//using System.Text;
//using System.Threading.Tasks;
//using InternshipManagement.API.Data.Context;
//using InternshipManagement.API.Data.Entities;
//using InternshipManagement.API.DTOs.Requests.Auth;
//using InternshipManagement.API.Services.Interfaces;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.IdentityModel.Tokens;

//namespace InternshipManagement.API.Services.Implementations
//{
//    public class AuthService : IAuthService
//    {
//        private readonly UserManager<AppUser> _userManager;
//        private readonly RoleManager<IdentityRole<int>> _roleManager;
//        private readonly IConfiguration _configuration;
//        private readonly ApplicationDbContext _context;
//        private readonly IUserService _userService;

//        public AuthService(
//            UserManager<AppUser> userManager,
//            RoleManager<IdentityRole<int>> roleManager,
//            IConfiguration configuration,
//            ApplicationDbContext context,
//            IUserService userService)
//        {
//            _userManager = userManager;
//            _roleManager = roleManager;
//            _configuration = configuration;
//            _context = context;
//            _userService = userService;
//        }

//        public async Task<TokenResponseDto> LoginAsync(LoginRequestDto request)
//        {
//            // 1. التحقق من وجود المستخدم
//            var user = await _userManager.FindByEmailAsync(request.Email);
//            if (user == null || !await _userManager.CheckPasswordAsync(user, request.Password))
//            {
//                throw new UnauthorizedAccessException("بيانات الاعتماد غير صحيحة");
//            }

//            // 2. التحقق من نوع المستخدم
//            if (string.IsNullOrEmpty(user.UserType) || user.UserType != request.UserType)
//            {
//                throw new UnauthorizedAccessException($"نوع المستخدم غير متطابق. المتوقع: {user.UserType}");
//            }

//            // 3. التحقق من حالة الحساب
//            if (!user.IsActive)
//            {
//                throw new UnauthorizedAccessException("الحساب غير نشط");
//            }

//            // 4. تحديث تاريخ آخر تسجيل دخول
//            user.LastLogin = DateTime.UtcNow;
//            await _userManager.UpdateAsync(user);

//            // 5. إنشاء الرمز المميز
//            var token = await GenerateJwtToken(user);
//            return token;
//        }

//        public async Task<TokenResponseDto> RegisterAsync(RegisterRequestDto request)
//        {
//            // 1. التحقق من وجود البريد الإلكتروني
//            if (await _userService.IsEmailExistsAsync(request.Email))
//            {
//                throw new InvalidOperationException("البريد الإلكتروني موجود بالفعل");
//            }

//            // 2. إنشاء مستخدم جديد
//            var user = new AppUser
//            {
//                UserName = request.Email,
//                Email = request.Email,
//                FirstName = request.FirstName,
//                LastName = request.LastName,
//                Phone = request.Phone,
//                UserType = request.UserType.ToLower(),
//                IsActive = true,
//                CreatedAt = DateTime.UtcNow
//            };

//            // 3. إنشاء حساب المستخدم
//            var result = await _userManager.CreateAsync(user, request.Password);
//            if (!result.Succeeded)
//            {
//                throw new InvalidOperationException($"فشل في إنشاء المستخدم: {string.Join(", ", result.Errors)}");
//            }

//            // 4. إضافة المستخدم إلى الدور المناسب
//            var roleResult = await _userManager.AddToRoleAsync(user, request.UserType.ToLower());
//            if (!roleResult.Succeeded)
//            {
//                // إذا فشل إضافة الدور، قم بحذف المستخدم
//                await _userManager.DeleteAsync(user);
//                throw new InvalidOperationException($"فشل في إضافة المستخدم إلى الدور: {string.Join(", ", roleResult.Errors)}");
//            }

//            // 5. إنشاء الرمز المميز
//            var token = await GenerateJwtToken(user);
//            return token;
//        }

//        public async Task<bool> LogoutAsync(int userId)
//        {
//            // يمكن إضافة تنفيذ لتخزين الرموز الملغاة إذا لزم الأمر
//            return true;
//        }

//        public Task<TokenResponseDto> RefreshTokenAsync(string refreshToken, int userId)
//        {
//            throw new NotImplementedException("لم يتم تنفيذ وظيفة تجديد الرمز بعد");
//        }

//        private async Task<TokenResponseDto> GenerateJwtToken(AppUser user)
//        {
//            // 1. الحصول على الصلاحيات (Claims)
//            var claims = new List<Claim>
//            {
//                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
//                new Claim(JwtRegisteredClaimNames.Email, user.Email),
//                new Claim(JwtRegisteredClaimNames.GivenName, user.FirstName),
//                new Claim(JwtRegisteredClaimNames.FamilyName, user.LastName),
//                new Claim("userType", user.UserType),
//                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString())
//            };

//            // 2. إضافة الأدوار إلى الـ Claims
//            var roles = await _userManager.GetRolesAsync(user);
//            foreach (var role in roles)
//            {
//                claims.Add(new Claim(ClaimTypes.Role, role));
//            }

//            // 3. إعداد مفاتيح التشفير
//            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["JwtSettings:Key"]));
//            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

//            // 4. حساب وقت انتهاء الصلاحية
//            var tokenValidityInMinutes = Convert.ToInt32(_configuration["JwtSettings:TokenValidityInMinutes"]);
//            var expires = DateTime.UtcNow.AddMinutes(tokenValidityInMinutes);

//            // 5. إنشاء الرمز المميز
//            var token = new JwtSecurityToken(
//                issuer: _configuration["JwtSettings:Issuer"],
//                audience: _configuration["JwtSettings:Audience"],
//                claims: claims,
//                expires: expires,
//                signingCredentials: creds
//            );

//            // 6. إنشاء الاستجابة
//            var tokenResponse = new TokenResponseDto
//            {
//                AccessToken = new JwtSecurityTokenHandler().WriteToken(token),
//                RefreshToken = Guid.NewGuid().ToString(), // سيتم تحسين هذا لاحقًا
//                Expiration = expires,
//                UserType = user.UserType,
//                UserId = user.Id,
//                UserName = $"{user.FirstName} {user.LastName}"
//            };

//            return tokenResponse;
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.LoginAsync(LoginRequestDto request)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<DTOs.Requests.Auth.TokenResponseDto> RegisterStudentAsync(StudentRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<DTOs.Requests.Auth.TokenResponseDto> RegisterTeacherAsync(TeacherRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        public Task<DTOs.Requests.Auth.TokenResponseDto> RegisterSupervisorAsync(SupervisorRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.RegisterAsync(RegisterRequestDto request)
//        {
//            throw new NotImplementedException();
//        }

//        public Task LoginRequestDto(LoginRequestDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.LoginAsync(LoginRequestDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.RegisterStudentAsync(StudentRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.RegisterTeacherAsync(TeacherRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.RegisterSupervisorAsync(SupervisorRegistrationDto request)
//        {
//            throw new NotImplementedException();
//        }

//        Task<DTOs.Requests.Auth.TokenResponseDto> IAuthService.RegisterAsync(RegisterRequestDto request)
//        {
//            throw new NotImplementedException();
//        }
//    }
//}