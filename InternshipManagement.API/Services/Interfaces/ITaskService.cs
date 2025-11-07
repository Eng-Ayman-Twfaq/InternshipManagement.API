using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Tasks;
using InternshipManagement.API.Extensions;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface ITaskService
    {
        Task<Task> CreateTaskAsync(CreateTaskDto createDto, ClaimsPrincipal currentUser);
        Task<Task> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto updateDto, ClaimsPrincipal currentUser);
        Task<Task> GetTaskByIdAsync(int taskId, ClaimsPrincipal currentUser);
        Task<List<Task>> GetTasksForInternshipAsync(int internshipId, ClaimsPrincipal currentUser);
        Task<List<Task>> GetTasksForStudentAsync(int studentId, string status = null);
        Task<List<Task>> GetTasksForSupervisorAsync(int supervisorId, string status = null);
    }
}