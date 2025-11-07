using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Visits;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class SiteVisitService : ISiteVisitService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public SiteVisitService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<SiteVisit> CreateSiteVisitAsync(CreateSiteVisitDto createDto, ClaimsPrincipal currentUser)
        {
            // 1. التحقق من الصلاحيات
            if (!currentUser.IsTeacher())
                throw new UnauthorizedAccessException("فقط المدرسون يمكنهم إنشاء زيارات المواقع");

            var teacherId = currentUser.GetUserId();
            if (createDto.TeacherId != teacherId)
                throw new UnauthorizedAccessException("لا يمكنك إنشاء زيارات باسم مدرس آخر");

            // 2. التحقق من وجود التدريب
            var internship = await _context.GetInternshipByIdAsync(createDto.InternshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {createDto.InternshipId} غير موجود");

            // 3. التحقق من وجود الطالب
            var student = await _context.GetStudentProfileAsync(internship.student_id);
            if (student == null)
                throw new KeyNotFoundException($"الطالب المرتبط بهذا التدريب غير موجود");

            // 4. التحقق من وجود مشرف الموقع
            var supervisor = await _context.GetSupervisorProfileAsync(internship.supervisor_id);
            if (supervisor == null)
                throw new KeyNotFoundException($"مشرف الموقع المرتبط بهذا التدريب غير موجود");

            // 5. التحقق من أن التدريب نشط
            if (internship.status != "active")
                throw new InvalidOperationException($"لا يمكن إنشاء زيارات لموقع بتدريب بحالة {internship.status}");

            // 6. التحقق من رقم الزيارة الفريد
            var existingVisit = await _context.GetSiteVisitByInternshipAndNumberAsync(createDto.InternshipId, createDto.VisitNumber);
            if (existingVisit != null)
                throw new ArgumentException($"زيارة برقم {createDto.VisitNumber} موجودة مسبقًا لهذا التدريب");

            // 7. إنشاء الزيارة
            var visit = new SiteVisit
            {
                internship_id = createDto.InternshipId,
                teacher_id = createDto.TeacherId,
                visit_date = createDto.VisitDate.Date,
                visit_number = createDto.VisitNumber,
                visit_time = createDto.VisitTime,
                visit_duration_minutes = createDto.VisitDurationMinutes,
                participants = createDto.Participants,
                discussion_points = createDto.DiscussionPoints,
                student_progress = createDto.StudentProgress,
                recommendations = createDto.Recommendations,
                follow_up_required = createDto.FollowUpRequired,
                follow_up_actions = createDto.FollowUpActions,
                next_visit_date = createDto.NextVisitDate?.Date,
                visit_report_file_path = createDto.VisitReportFilePath,
                created_at = DateTime.UtcNow
            };

            // 8. حفظ الزيارة في قاعدة البيانات
            return await _context.AddSiteVisitAsync(visit);
        }

        public async Task<SiteVisit> GetVisitByIdAsync(int visitId, ClaimsPrincipal currentUser)
        {
            var visit = await _context.GetSiteVisitByIdAsync(visitId);
            if (visit == null)
                throw new KeyNotFoundException($"الزيارة ذات المعرف {visitId} غير موجودة");

            // الحصول على التدريب المرتبط
            var internship = await _context.GetInternshipByIdAsync(visit.internship_id);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب المرتبط بالزيارة غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه الزيارة");
            
            if (userType == "teacher" && visit.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه الزيارة");
            
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه الزيارة");

            // تحميل العلاقات
            visit.Internship = internship;
            visit.Teacher = await _context.GetTeacherProfileAsync(visit.teacher_id);
            visit.Student = await _context.GetStudentProfileAsync(internship.student_id);
            visit.Supervisor = await _context.GetSupervisorProfileAsync(internship.supervisor_id);

            return visit;
        }

        public async Task<List<SiteVisit>> GetVisitsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض زيارات هذا التدريب");
            
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض زيارات هذا التدريب");
            
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض زيارات هذا التدريب");

            return await _context.GetSiteVisitsByInternshipIdAsync(internshipId);
        }

        public async Task<List<SiteVisit>> GetVisitsForStudentAsync(int studentId, ClaimsPrincipal currentUser)
        {
            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && studentId != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض زيارات هذا الطالب");
            
            return await _context.GetSiteVisitsByStudentIdAsync(studentId);
        }
    }
}