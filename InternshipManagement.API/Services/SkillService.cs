


using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Skills;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class SkillService : ISkillService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public SkillService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Skill> CreateSkillAsync(CreateSkillDto createDto)
        {
            // 1. التحقق من وجود المهارة مسبقًا
            var existingSkill = await _context.GetSkillByNameAsync(createDto.SkillName);
            if (existingSkill != null)
                throw new ArgumentException($"المهارة باسم {createDto.SkillName} موجودة مسبقًا");

            // 2. إنشاء المهارة
            var skill = new Skill
            {
                skill_name = createDto.SkillName,
                skill_category = createDto.SkillCategory,
                description = createDto.Description
            };

            // 3. حفظ المهارة في قاعدة البيانات
            return await _context.AddSkillAsync(skill);
        }

        public async Task<Skill> GetSkillByIdAsync(int skillId)
        {
            return await _context.GetSkillByIdAsync(skillId);
        }

        public async Task<List<Skill>> GetAllSkillsAsync(string category = null)
        {
            return await _context.GetAllSkillsAsync(category);
        }

        public async Task<InternshipSkill> AddSkillToInternshipAsync(AddInternshipSkillDto addDto, int currentUserId)
        {
            // 1. التحقق من وجود التدريب
            var internship = await _context.GetInternshipByIdAsync(addDto.InternshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {addDto.InternshipId} غير موجود");

            // 2. التحقق من وجود المهارة
            var skill = await _context.GetSkillByIdAsync(addDto.SkillId);
            if (skill == null)
                throw new KeyNotFoundException($"المهارة ذات المعرف {addDto.SkillId} غير موجودة");

            // 3. التحقق من أن المستخدم هو الطالب أو المشرف أو المدرس للتدريب
            bool hasAccess = false;
            if (internship.student_id == currentUserId)
                hasAccess = true;
            else if (internship.supervisor_id == currentUserId)
                hasAccess = true;
            else if (internship.teacher_id == currentUserId)
                hasAccess = true;

            if (!hasAccess)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لإضافة مهارات لهذا التدريب");

            // 4. التحقق من عدم وجود المهارة مسبقًا للتدريب
            var existingInternshipSkill = await _context.GetInternshipSkillAsync(addDto.InternshipId, addDto.SkillId);
            if (existingInternshipSkill != null)
                throw new ArgumentException($"المهارة {skill.skill_name} موجودة مسبقًا لهذا التدريب");

            // 5. إضافة المهارة للتدريب
            var internshipSkill = new InternshipSkill
            {
                internship_id = addDto.InternshipId,
                skill_id = addDto.SkillId,
                proficiency_level = addDto.ProficiencyLevel,
                verified_by_supervisor = false,
                verified_by_teacher = false,
                notes = addDto.Notes
            };

            return await _context.AddInternshipSkillAsync(internshipSkill);
        }

        public async Task<List<InternshipSkill>> GetSkillsForInternshipAsync(int internshipId)
        {
            return await _context.GetInternshipSkillsAsync(internshipId);
        }

        public async Task<List<InternshipSkill>> GetSkillsForStudentAsync(int studentId)
        {
            return await _context.GetStudentSkillsAsync(studentId);
        }
    }
}