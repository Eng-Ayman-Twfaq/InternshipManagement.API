using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Skills;

namespace InternshipManagement.API.Services.Interfaces
{
    public interface ISkillService
    {
        Task<Skill> CreateSkillAsync(CreateSkillDto createDto);
        Task<Skill> GetSkillByIdAsync(int skillId);
        Task<List<Skill>> GetAllSkillsAsync(string category = null);
        Task<InternshipSkill> AddSkillToInternshipAsync(AddInternshipSkillDto addDto, int currentUserId);
        Task<List<InternshipSkill>> GetSkillsForInternshipAsync(int internshipId);
        Task<List<InternshipSkill>> GetSkillsForStudentAsync(int studentId);
    }
}