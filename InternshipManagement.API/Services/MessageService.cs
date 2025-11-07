using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.DTOs.Requests.Messages;
using InternshipManagement.API.Extensions;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class MessageService : IMessageService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public MessageService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Message> CreateMessageAsync(CreateMessageDto createDto, ClaimsPrincipal currentUser)
        {
            var senderId = currentUser.GetUserId();
            var userType = currentUser.GetUserType();

            // 1. التحقق من وجود المستقبل
            var receiver = await _context.GetUserByIdAsync(createDto.ReceiverId);
            if (receiver == null)
                throw new KeyNotFoundException($"المستخدم ذو المعرف {createDto.ReceiverId} غير موجود");

            // 2. التحقق من وجود التدريب إذا كان موجودًا
            if (createDto.InternshipId.HasValue)
            {
                var internship = await _context.GetInternshipByIdAsync(createDto.InternshipId.Value);
                if (internship == null)
                    throw new KeyNotFoundException($"التدريب ذو المعرف {createDto.InternshipId} غير موجود");

                // 3. التحقق من الصلاحيات
                bool hasAccess = false;
                if (userType == "student" && internship.student_id == senderId)
                    hasAccess = true;
                else if (userType == "teacher" && internship.teacher_id == senderId)
                    hasAccess = true;
                else if (userType == "supervisor" && internship.supervisor_id == senderId)
                    hasAccess = true;
                else if (userType == "admin")
                    hasAccess = true;

                if (!hasAccess)
                    throw new UnauthorizedAccessException("ليس لديك صلاحية لإرسال رسائل لهذا التدريب");
            }

            // 4. إنشاء الرسالة
            var message = new Message
            {
                sender_id = senderId,
                receiver_id = createDto.ReceiverId,
                internship_id = createDto.InternshipId,
                message_subject = createDto.MessageSubject,
                message_body = createDto.MessageBody,
                sent_date = DateTime.UtcNow,
                is_read = false,
                read_date = null,
                is_important = createDto.IsImportant,
                parent_message_id = createDto.ParentMessageId
            };

            // 5. حفظ الرسالة في قاعدة البيانات
            return await _context.AddMessageAsync(message);
        }

        public async Task<Message> GetMessageByIdAsync(int messageId, ClaimsPrincipal currentUser)
        {
            var message = await _context.GetMessageByIdAsync(messageId);
            if (message == null)
                throw new KeyNotFoundException($"الرسالة ذات المعرف {messageId} غير موجودة");

            var userId = currentUser.GetUserId();
            var userType = currentUser.GetUserType();

            // التحقق من الصلاحيات (يجب أن يكون المرسل أو المستقبل)
            if (message.sender_id != userId && message.receiver_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض هذه الرسالة");

            // تحميل العلاقات
            message.Sender = await _context.GetUserByIdAsync(message.sender_id);
            message.Receiver = await _context.GetUserByIdAsync(message.receiver_id);
            
            if (message.internship_id.HasValue)
            {
                message.Internship = await _context.GetInternshipByIdAsync(message.internship_id.Value);
            }

            return message;
        }

        public async Task<List<Message>> GetMessagesForUserAsync(int userId, ClaimsPrincipal currentUser, bool includeRead = false)
        {
            var currentUserId = currentUser.GetUserId();
            
            // التحقق من الصلاحيات
            if (currentUserId != userId && !currentUser.IsAdmin())
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض رسائل هذا المستخدم");

            return await _context.GetMessagesForUserAsync(userId, includeRead);
        }

        public async Task<List<Message>> GetMessagesForInternshipAsync(int internshipId, ClaimsPrincipal currentUser)
        {
            var internship = await _context.GetInternshipByIdAsync(internshipId);
            if (internship == null)
                throw new KeyNotFoundException($"التدريب ذو المعرف {internshipId} غير موجود");

            var userId = currentUser.GetUserId();
            var userType = currentUser.GetUserType();

            // التحقق من الصلاحيات
            bool hasAccess = false;
            if (userType == "student" && internship.student_id == userId)
                hasAccess = true;
            else if (userType == "teacher" && internship.teacher_id == userId)
                hasAccess = true;
            else if (userType == "supervisor" && internship.supervisor_id == userId)
                hasAccess = true;
            else if (userType == "admin")
                hasAccess = true;

            if (!hasAccess)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض رسائل هذا التدريب");

            return await _context.GetMessagesForInternshipAsync(internshipId);
        }

        public async Task<bool> MarkMessageAsReadAsync(int messageId, ClaimsPrincipal currentUser)
        {
            var message = await _context.GetMessageByIdAsync(messageId);
            if (message == null)
                throw new KeyNotFoundException($"الرسالة ذات المعرف {messageId} غير موجودة");

            var userId = currentUser.GetUserId();

            // التحقق من الصلاحيات (يجب أن يكون المستقبل)
            if (message.receiver_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتعليم هذه الرسالة كمقروءة");

            // تحديث حالة الرسالة
            message.is_read = true;
            message.read_date = DateTime.UtcNow;

            return await _context.UpdateMessageAsync(message);
        }
    }
}