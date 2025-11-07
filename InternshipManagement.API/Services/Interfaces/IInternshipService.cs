using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Internships;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IInternshipService
    {
        Task<Internship> CreateInternshipAsync(CreateInternshipDto createDto, int createdByUserId);
        Task<Internship> UpdateInternshipStatusAsync(int internshipId, UpdateInternshipStatusDto updateDto, ClaimsPrincipal currentUser);
        Task<Internship> GetInternshipDetailsAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<List<Internship>> GetInternshipsForStudentAsync(int studentId);
        Task<List<Internship>> GetInternshipsForTeacherAsync(int teacherId);
        Task<List<Internship>> GetInternshipsForSupervisorAsync(int supervisorId);
    }
}