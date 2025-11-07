using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Internships;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class InternshipService : IInternshipService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public InternshipService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Internship> CreateInternshipAsync(CreateInternshipDto createDto, int createdByUserId)
        {
            // 1. التحقق من وجود الطالب والمشرف والمدرس
            var student = await _context.GetStudentProfileAsync(createDto.StudentId);
            if (student == null)
                throw new KeyNotFoundException($"الطالب ذو المعرف {createDto.StudentId} غير موجود");

            var supervisor = await _context.GetSupervisorProfileAsync(createDto.SupervisorId);
            if (supervisor == null)
                throw new KeyNotFoundException($"المشرف ذو المعرف {createDto.SupervisorId} غير موجود");

            var teacher = await _context.GetTeacherProfileAsync(createDto.TeacherId);
            if (teacher == null)
                throw new KeyNotFoundException($"المدرس ذو المعرف {createDto.TeacherId} غير موجود");

            // 2. التحقق من التواريخ
            if (createDto.StartDate > createDto.EndDate)
                throw new ArgumentException("تاريخ البدء لا يمكن أن يكون بعد تاريخ الانتهاء");

            if (createDto.EndDate < DateTime.UtcNow.Date)
                throw new ArgumentException("لا يمكن إنشاء تدريب بتاريخ انتهاء سابق");

            // 3. إنشاء كائن التدريب
            var internship = new Internship
            {
                student_id = createDto.StudentId,
                company_name = createDto.CompanyName,
                supervisor_id = createDto.SupervisorId,
                teacher_id = createDto.TeacherId,
                start_date = createDto.StartDate.Date,
                end_date = createDto.EndDate.Date,
                duration_weeks = createDto.DurationWeeks,
                internship_title = createDto.InternshipTitle,
                internship_description = createDto.InternshipDescription,
                status = createDto.Status,
                total_hours = createDto.TotalHours,
                created_at = DateTime.UtcNow,
                updated_at = DateTime.UtcNow
            };

            // 4. إضافة التدريب إلى قاعدة البيانات
            return await _context.AddInternshipAsync(internship);
        }

        public async Task<Internship> UpdateInternshipStatusAsync(int internshipId, UpdateInternshipStatusDto updateDto, ClaimsPrincipal currentUser)
        {
            // 1. الحصول على التدريب الحالي
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            // 2. التحقق من الصلاحيات
            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // يمكن للمدرس والمشرف والمسؤول تغيير حالة التدريب
            if (userType != "admin" && userType != "teacher" && userType != "supervisor")
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتغيير حالة التدريب");

            // إذا كان المستخدم مدرسًا، يجب أن يكون المدرس المشرف على هذا التدريب
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتغيير حالة هذا التدريب");

            // إذا كان المستخدم مشرفًا، يجب أن يكون مشرف الموقع على هذا التدريب
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتغيير حالة هذا التدريب");

            // 3. التحقق من الحالة الجديدة
            var validStatuses = new[] { "pending", "approved", "rejected", "active", "completed", "cancelled" };
            if (!validStatuses.Contains(updateDto.Status))
                throw new ArgumentException("الحالة الجديدة غير صالحة");

            // 4. تحديث الحالة
            internship.status = updateDto.Status;
            internship.updated_at = DateTime.UtcNow;

            // 5. حفظ التغييرات
            return await _context.UpdateInternshipAsync(internship);
        }

        public async Task<Internship> GetInternshipDetailsAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            // 2. التحقق من الصلاحيات
            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // يمكن للمسؤول رؤية كل التدريبات
            if (userType == "admin")
                return internship;

            // يمكن للطالب رؤية تدريباته فقط
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التدريب");

            // يمكن للمدرس رؤية التدريبات التي يشرف عليها فقط
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التدريب");

            // يمكن للمشرف رؤية التدريبات التي يشرف عليها فقط
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذا التدريب");

            return internship;
        }

        public async Task<List<Internship>> GetInternshipsForStudentAsync(int studentId)
        {
            return await _context.GetInternshipsByStudentIdAsync(studentId);
        }

        public async Task<List<Internship>> GetInternshipsForTeacherAsync(int teacherId)
        {
            return await _context.GetInternshipsByTeacherIdAsync(teacherId);
        }

        public async Task<List<Internship>> GetInternshipsForSupervisorAsync(int supervisorId)
        {
            return await _context.GetInternshipsBySupervisorIdAsync(supervisorId);
        }
    }
}