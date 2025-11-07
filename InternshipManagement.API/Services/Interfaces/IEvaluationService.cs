using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Evaluations;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface IEvaluationService
    {
        Task<SiteEvaluation> CreateEvaluationAsync(CreateEvaluationDto createDto, ClaimsPrincipal currentUser);
        Task<SiteEvaluation> GetEvaluationByIdAsync(int evaluationId, ClaimsPrincipal currentUser);
        Task<List<SiteEvaluation>> GetEvaluationsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<List<SiteEvaluation>> GetEvaluationsForStudentAsync(int studentId, ClaimsPrincipal currentUser);
    }
}