using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Evaluations;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;
using System.Security.Claims;
namespace InternshipManagement.API.Services
{
    public class EvaluationService : IEvaluationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public EvaluationService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<SiteEvaluation> CreateEvaluationAsync(CreateEvaluationDto createDto, ClaimsPrincipal currentUser)
        {
            // 1. التحقق من الصلاحيات
            if (!currentUser.IsSupervisor())
                throw new UnauthorizedAccessException("فقط مشرفي المواقع يمكنهم إنشاء التقييمات");

            var supervisorId = currentUser.GetUserId();
            if (createDto.SupervisorId != supervisorId)
                throw new UnauthorizedAccessException("لا يمكنك إنشاء تقييمات باسم مشرف آخر");

            // 2. التحقق من وجود التدريب
            var internship = await _context.GetInternshipByIdAsync(createDto.InternshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {createDto.InternshipId} غير موجود");

            // 3. التحقق من أن التدريب نشط أو مكتمل
            if (internship.status != "active" && internship.status != "completed")
                throw new InvalidOperationException($"لا يمكن إنشاء تقييم لتدريب بحالة {internship.status}");

            // 4. حساب الدرجة الإجمالية إذا لم تكن موجودة
            decimal? overallScore = createDto.OverallScore;
            if (!overallScore.HasValue)
            {
                var scores = new List<int?>
                {
                    createDto.ProfessionalismScore,
                    createDto.TechnicalSkillsScore,
                    createDto.CommunicationScore,
                    createDto.TeamworkScore,
                    createDto.ProblemSolvingScore,
                    createDto.AttendanceScore
                };
                
                var validScores = scores.Where(s => s.HasValue).Select(s => s.Value).ToList();
                if (validScores.Count > 0)
                {
                    overallScore = (decimal)validScores.Average();
                }
            }

            // 5. إنشاء التقييم
            var evaluation = new SiteEvaluation
            {
                internship_id = createDto.InternshipId,
                supervisor_id = createDto.SupervisorId,
                evaluation_date = createDto.EvaluationDate,
                professionalism_score = createDto.ProfessionalismScore,
                technical_skills_score = createDto.TechnicalSkillsScore,
                communication_score = createDto.CommunicationScore,
                teamwork_score = createDto.TeamworkScore,
                problem_solving_score = createDto.ProblemSolvingScore,
                attendance_score = createDto.AttendanceScore,
                overall_score = overallScore,
                strengths = createDto.Strengths,
                areas_for_improvement = createDto.AreasForImprovement,
                final_comments = createDto.FinalComments,
                recommendation = createDto.Recommendation,
                is_final = createDto.IsFinal
            };

            // 6. حفظ التقييم في قاعدة البيانات
            return await _context.AddSiteEvaluationAsync(evaluation);
        }

        public async Task<SiteEvaluation> GetEvaluationByIdAsync(int evaluationId, ClaimsPrincipal currentUser)
        {
            var evaluation = await _context.GetEvaluationByIdAsync(evaluationId);
            if (evaluation == null)
                throw new KeyNotFoundException($"التقييم ذو المعرف {evaluationId} غير موجود");

            // الحصول على التدريب المرتبط
            var internship = await _context.GetInternshipByIdAsync(evaluation.internship_id);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب المرتبط بالتقييم غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التقييم");
            
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التقييم");
            
            if (userType == "supervisor" && evaluation.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التقييم");

            // تحميل العلاقات
            evaluation.Internship = internship;
            evaluation.Supervisor = await _context.GetSupervisorProfileAsync(evaluation.supervisor_id);
            evaluation.Student = await _context.GetStudentProfileAsync(internship.student_id);

            return evaluation;
        }

        public async Task<List<SiteEvaluation>> GetEvaluationsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقييمات هذا التدريب");
            
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقييمات هذا التدريب");
            
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقييمات هذا التدريب");

            return await _context.GetEvaluationsByInternshipIdAsync(internshipId);
        }

        public async Task<List<SiteEvaluation>> GetEvaluationsForStudentAsync(int studentId, ClaimsPrincipal currentUser)
        {
            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && studentId != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقييمات هذا الطالب");
            
            if (userType == "teacher")
            {
                // الحصول على جميع التدريبات التي يشرف عليها هذا المدرس للطالب
                var internships = await _context.GetInternshipsByTeacherIdAsync(userId);
                var studentInternships = internships.Where(i => i.student_id == studentId).ToList();
                if (studentInternships.Count == 0)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقييمات هذا الطالب");
            }

            return await _context.GetEvaluationsByStudentIdAsync(studentId);
        }
    }
}