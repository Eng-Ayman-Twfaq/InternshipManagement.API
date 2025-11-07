using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Tasks;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class TaskService : ITaskService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public TaskService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Task> CreateTaskAsync(CreateTaskDto createDto, ClaimsPrincipal currentUser)
        {
            // 1. التحقق من الصلاحيات
            if (!currentUser.IsSupervisor())
                throw new UnauthorizedAccessException("فقط مشرفي المواقع يمكنهم إنشاء المهام");

            var supervisorId = currentUser.GetUserId();
            if (createDto.SupervisorId != supervisorId)
                throw new UnauthorizedAccessException("لا يمكنك إنشاء مهام باسم مشرف آخر");

            // 2. التحقق من وجود التدريب
            var internship = await _context.GetInternshipByIdAsync(createDto.InternshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {createDto.InternshipId} غير موجود");

            // 3. التحقق من أن التدريب نشط
            if (internship.status != "active")
                throw new InvalidOperationException($"لا يمكن إنشاء مهام لتدريب بحالة {internship.status}");

            // 4. التحقق من تاريخ الاستحقاق
            if (createDto.Deadline < DateTime.UtcNow)
                throw new ArgumentException("تاريخ الاستحقاق لا يمكن أن يكون في الماضي");

            // 5. إنشاء المهمة
            var task = new Task
            {
                internship_id = createDto.InternshipId,
                supervisor_id = createDto.SupervisorId,
                task_title = createDto.TaskTitle,
                task_description = createDto.TaskDescription,
                assigned_date = DateTime.UtcNow,
                deadline = createDto.Deadline.Date,
                priority = createDto.Priority,
                status = createDto.Status,
                student_notes = null,
                supervisor_feedback = null,
                completion_date = null
            };

            // 6. حفظ المهمة في قاعدة البيانات
            return await _context.AddTaskAsync(task);
        }

        public async Task<Task> GetTaskByIdAsync(int taskId, ClaimsPrincipal currentUser)
        {
            var task = await _context.GetTaskByIdAsync(taskId);
            if (task == null)
                throw new KeyNotFoundException($"المهمة ذات المعرف {taskId} غير موجودة");

            // الحصول على التدريب المرتبط
            var internship = await _context.GetInternshipByIdAsync(task.internship_id);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب المرتبط بالمهمة غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه المهمة");
            
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه المهمة");
            
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض تفاصيل هذه المهمة");

            // تحميل العلاقات
            task.Student = await _context.GetStudentProfileAsync(internship.student_id);
            task.Supervisor = await _context.GetSupervisorProfileAsync(internship.supervisor_id);
            task.Internship = internship;

            return task;
        }

        public async Task<Task> UpdateTaskStatusAsync(int taskId, UpdateTaskStatusDto updateDto, ClaimsPrincipal currentUser)
        {
            // 1. الحصول على المهمة
            var task = await _context.GetTaskByIdAsync(taskId);
            if (task == null)
                throw new KeyNotFoundException($"المهمة ذات المعرف {taskId} غير موجودة");

            // الحصول على التدريب المرتبط
            var internship = await _context.GetInternshipByIdAsync(task.internship_id);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب المرتبط بالمهمة غير موجود");

            // 2. التحقق من الصلاحيات
            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // إذا كان المستخدم طالبًا، يمكنه فقط تحديث حالة المهمة والتعليقات
            if (userType == "student")
            {
                // التحقق من أن المستخدم هو طالب هذا التدريب
                if (internship.student_id != userId)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لتحديث هذه المهمة");
                
                // تحديث حالة المهمة والتعليقات
                if (updateDto.Status != null)
                {
                    var validStatuses = new[] { "pending", "in_progress", "completed" };
                    if (!validStatuses.Contains(updateDto.Status))
                        throw new ArgumentException("الحالة غير صالحة للمهمة");
                    
                    task.status = updateDto.Status;
                    
                    // إذا تم تحديد الحالة كـ "completed"، ضع تاريخ الإكمال
                    if (updateDto.Status == "completed")
                    {
                        task.completion_date = DateTime.UtcNow;
                    }
                }
                
                if (updateDto.StudentNotes != null)
                {
                    task.student_notes = updateDto.StudentNotes;
                }
            }
            // إذا كان المستخدم مشرفًا، يمكنه تحديث الحالة والرد
            else if (userType == "supervisor")
            {
                // التحقق من أن المستخدم هو مشرف هذه المهمة
                if (task.supervisor_id != userId)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لتحديث هذه المهمة");
                
                if (updateDto.Status != null)
                {
                    var validStatuses = new[] { "pending", "in_progress", "completed", "overdue" };
                    if (!validStatuses.Contains(updateDto.Status))
                        throw new ArgumentException("الحالة غير صالحة للمهمة");
                    
                    task.status = updateDto.Status;
                }
                
                if (updateDto.SupervisorFeedback != null)
                {
                    task.supervisor_feedback = updateDto.SupervisorFeedback;
                }
            }
            else
            {
                throw new UnauthorizedAccessException("نوع المستخدم غير مصرح له بتحديث المهام");
            }

            task.updated_at = DateTime.UtcNow;
            return await _context.UpdateTaskAsync(task);
        }

        public async Task<List<Task>> GetTasksForInternshipAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            var userType = currentUser.GetUserType();
            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات
            if (userType == "student" && internship.student_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض مهام هذا التدريب");
            
            if (userType == "teacher" && internship.teacher_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض مهام هذا التدريب");
            
            if (userType == "supervisor" && internship.supervisor_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض مهام هذا التدريب");

            return await _context.GetTasksByInternshipIdAsync(internshipId);
        }

        public async Task<List<Task>> GetTasksForStudentAsync(int studentId, string status = null)
        {
            return await _context.GetTasksByStudentIdAsync(studentId, status);
        }

        public async Task<List<Task>> GetTasksForSupervisorAsync(int supervisorId, string status = null)
        {
            return await _context.GetTasksBySupervisorIdAsync(supervisorId, status);
        }
    }
}