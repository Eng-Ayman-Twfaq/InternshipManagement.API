using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Reports;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IReportService
    {
        Task<Report> CreateReportAsync(CreateReportDto createDto, ClaimsPrincipal currentUser);
        Task<Report> SubmitReportAsync(SubmitReportDto submitDto, ClaimsPrincipal currentUser);
        Task<Report> GetReportByIdAsync(int reportId, ClaimsPrincipal currentUser);
        Task<List<Report>> GetReportsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<List<Report>> GetReportsForStudentAsync(int studentId, string reportType = null, string status = null);
    }
}