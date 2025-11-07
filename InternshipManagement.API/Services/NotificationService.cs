using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using InternshipManagement.API.Data.Context;
using InternshipManagement.API.Data.Entities;
using InternshipManagement.API.Services.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InternshipManagement.API.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public NotificationService(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<Notification> CreateNotificationAsync(int userId, string notificationType, string title, string message, string relatedEntityType = null, int? relatedEntityId = null, string actionUrl = null, string priority = "medium")
        {
            // 1. التحقق من وجود المستخدم
            var user = await _context.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"المستخدم ذو المعرف {userId} غير موجود");

            // 2. إنشاء الإشعار
            var notification = new Notification
            {
                user_id = userId,
                notification_type = notificationType,
                notification_title = title,
                notification_message = message,
                related_entity_type = relatedEntityType,
                related_entity_id = relatedEntityId,
                action_url = actionUrl,
                priority = priority,
                is_read = false,
                created_at = DateTime.UtcNow
            };

            // 3. حفظ الإشعار في قاعدة البيانات
            return await _context.AddNotificationAsync(notification);
        }

        public async Task<List<Notification>> GetNotificationsForUserAsync(int userId, bool includeRead = false)
        {
            // 1. التحقق من وجود المستخدم
            var user = await _context.GetUserByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"المستخدم ذو المعرف {userId} غير موجود");

            return await _context.GetNotificationsForUserAsync(userId, includeRead);
        }

        public async Task<Notification> GetNotificationByIdAsync(int notificationId, int userId)
        {
            // 1. الحصول على الإشعار
            var notification = await _context.GetNotificationByIdAsync(notificationId);
            if (notification == null)
                throw new KeyNotFoundException($"الإشعار ذو المعرف {notificationId} غير موجود");

            // 2. التحقق من أن الإشعار مملوك للمستخدم
            if (notification.user_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لعرض هذا الإشعار");

            return notification;
        }

        public async Task<bool> MarkNotificationAsReadAsync(int notificationId, int userId)
        {
            // 1. الحصول على الإشعار
            var notification = await _context.GetNotificationByIdAsync(notificationId);
            if (notification == null)
                throw new KeyNotFoundException($"الإشعار ذو المعرف {notificationId} غير موجود");

            // 2. التحقق من أن الإشعار مملوك للمستخدم
            if (notification.user_id != userId)
                throw new UnauthorizedAccessException("ليس لديك صلاحية لتعليم هذا الإشعار كمقروء");

            // 3. تحديث حالة الإشعار
            notification.is_read = true;
            return await _context.UpdateNotificationAsync(notification);
        }

        public async Task<int> GetUnreadNotificationsCountAsync(int userId)
        {
            return await _context.GetUnreadNotificationsCountAsync(userId);
        }
    }
}