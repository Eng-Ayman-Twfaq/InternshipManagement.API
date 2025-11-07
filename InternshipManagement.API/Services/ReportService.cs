using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Reports;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class ReportService : IReportService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public ReportService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Report> CreateReportAsync(CreateReportDto createDto, ClaimsPrincipal currentUser)
        {
            if (!currentUser.IsStudent())
                throw new UnauthorizedAccessException("فقط الطلاب يمكنهم إنشاء التقارير");

            var studentId = currentUser.GetUserId();

            var internship = await _context.GetInternshipByIdAsync(createDto.InternshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {createDto.InternshipId} غير موجود");
            if (internship.student_id != studentId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لإنشاء تقارير لهذا التدريب");
            if (internship.status != "active")
                throw new InvalidOperationException($"لا يمكن إنشاء تقارير لتدريب بحالة {internship.status}");

            var report = new Report
            {
                internship_id = createDto.InternshipId,
                task_id = createDto.TaskId,
                report_title = createDto.ReportTitle,
                report_description = createDto.ReportDescription,
                report_type = createDto.ReportType,
                report_period = createDto.ReportPeriod,
                submission_date = DateTime.UtcNow,
                status = "submitted"
            };

            return await _context.AddReportAsync(report); // ← هذه الدالة يجب أن تُعيد Task<Report>
        }

        public async Task<Report> SubmitReportAsync(SubmitReportDto submitDto, ClaimsPrincipal currentUser)
        {
            var report = await _context.GetReportByIdAsync(submitDto.ReportId);
            if (report == null)
                throw new KeyNotFoundException($"التقرير ذو المعرف {submitDto.ReportId} غير موجود");

            var internship = await _context.GetInternshipByIdAsync(report.internship_id);
            if (internship == null)
                throw new KeyNotFoundException("التدريب المرتبط بالتقرير غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            if (userType == "student")
            {
                if (internship.student_id != userId)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لتحديث هذا التقرير");
                if (submitDto.Status != "submitted")
                    throw new UnauthorizedAccessException("الطالب يمكنه فقط تحديد حالة التقرير إلى 'مقدم'");
            }
            else if (userType == "teacher" || userType == "supervisor")
            {
                if (userType == "teacher" && internship.teacher_id != userId)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لتحديث هذا التقرير");
                if (userType == "supervisor" && internship.supervisor_id != userId)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لتحديث هذا التقرير");
                if (!new[] { "under_review", "approved", "needs_revision" }.Contains(submitDto.Status))
                    throw new ArgumentException("الحالة غير صالحة لهذا التقرير");
            }
            else
            {
                throw new UnauthorizedAccessException("نوع المستخدم غير مصرح له بتحديث التقارير");
            }

            report.status = submitDto.Status;

            if (userType == "teacher")
            {
                report.teacher_feedback = submitDto.TeacherFeedback;
                report.teacher_feedback_date = DateTime.UtcNow;
                report.grade = submitDto.Grade;
            }
            else if (userType == "supervisor")
            {
                report.supervisor_feedback = submitDto.SupervisorFeedback;
                report.supervisor_feedback_date = DateTime.UtcNow;
            }

            return await _context.UpdateReportAsync(report); // ← يجب أن تُعيد Task<Report>
        }

        public async Task<Report> GetReportByIdAsync(int reportId, ClaimsPrincipal currentUser)
        {
            var report = await _context.GetReportByIdAsync(reportId);
            if (report == null)
                throw new KeyNotFoundException($"التقرير ذو المعرف {reportId} غير موجود");

            var internship = await _context.GetInternshipByIdAsync(report.internship_id);
            if (internship == null)
                throw new KeyNotFoundException("التدريب المرتبط بالتقرير غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض هذا التقرير");
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض هذا التقرير");
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض هذا التقرير");

            // ملاحظة: هذه الدوال يجب أن تكون مُعرّفة في ApplicationDbContext (سنصلحها لاحقًا)
            report.Internship = internship;
            report.Student = await _context.GetStudentProfileWithUserAsync(internship.student_id);
            report.Teacher = await _context.GetTeacherProfileWithUserAsync(internship.teacher_id);
            report.Supervisor = await _context.GetSupervisorProfileWithUserAsync(internship.supervisor_id);

            return report;
        }

        public async Task<List<Report>> GetReportsForInternshipAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقارير هذا التدريب");
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقارير هذا التدريب");
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقارير هذا التدريب");

            return await _context.GetReportsByInternshipIdAsync(internshipId); // ← يجب أن تكون موجودة
        }

        // ✅ إضافة الدالة الناقصة لتطابق الواجهة:
        public async Task<List<Report>> GetReportsForStudentAsync(int studentId, ClaimsPrincipal currentUser)
        {
            // تحقق من الصلاحية: الطالب فقط يمكنه رؤية تقاريره
            var requestedStudentId = currentUser.GetUserId();
            if (currentUser.GetUserType() != "student" || requestedStudentId != studentId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تقارير هذا الطالب");

            return await _context.GetReportsByStudentIdAsync(studentId);
        }

        public Task<List<Report>> GetReportsForStudentAsync(int studentId, string reportType = null, string status = null)
        {
            throw new NotImplementedException();
        }
    }
}