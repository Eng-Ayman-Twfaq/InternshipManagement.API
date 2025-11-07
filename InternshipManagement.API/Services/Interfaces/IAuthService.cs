using System.Threading.Tasks;
using InternshipManagement.API.DTOs.Requests.Auth;
using InternshipManagement.API.DTOs.Requests.Users;
using InternshipManagement.API.DTOs.Responses;
using InternshipManagement.API.Services.Implementations;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IAuthService
    {
        Task<DTOs.Requests.Auth.TokenResponseDto> LoginAsync(LoginRequestDto request);
        Task<DTOs.Requests.Auth.TokenResponseDto> RegisterStudentAsync(StudentRegistrationDto request);
        Task<DTOs.Requests.Auth.TokenResponseDto> RegisterTeacherAsync(TeacherRegistrationDto request);
        Task<DTOs.Requests.Auth.TokenResponseDto> RegisterSupervisorAsync(SupervisorRegistrationDto request);
        Task<bool> LogoutAsync(int userId);
        Task<DTOs.Requests.Auth.TokenResponseDto> RegisterAsync(DTOs.Requests.Auth.RegisterRequestDto request);
        Task LoginRequestDto(LoginRequestDto request);
    }
}