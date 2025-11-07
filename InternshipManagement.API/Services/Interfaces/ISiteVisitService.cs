using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Visits;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface ISiteVisitService
    {
        Task<SiteVisit> CreateSiteVisitAsync(CreateSiteVisitDto createDto, ClaimsPrincipal currentUser);
        Task<SiteVisit> GetVisitByIdAsync(int visitId, ClaimsPrincipal currentUser);
        Task<List<SiteVisit>> GetVisitsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<List<SiteVisit>> GetVisitsForStudentAsync(int studentId, ClaimsPrincipal currentUser);
    }
}