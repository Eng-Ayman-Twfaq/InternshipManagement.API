# نظام إدارة المتدربين
## Internship Management System - ASP.NET Core Web API

### المتطلبات الأساسية
- Visual Studio 2019
- .NET Core 2.1 SDK
- MySQL Server (عبر XAMPP)
- phpMyAdmin لإدارة قاعدة البيانات

### إعداد المشروع
1. استيراد قاعدة البيانات من الملف المتوفر
2. تعديل سلسلة الاتصال في `appsettings.json` حسب إعدادات XAMPP لديك
3. بناء المشروع باستخدام `Ctrl + Shift + B`
4. تشغيل المشروع باستخدام `F5`

### هيكل المشروع
InternshipManagement.API/
├── Controllers/ # وحدات التحكم API
├── Core/
│ └── Middleware/ # وسطاء المعالجة
├── Data/
│ ├── Context/ # سياق قاعدة البيانات
│ └── Entities/ # كيانات قاعدة البيانات
├── DTOs/ # نماذج نقل البيانات
│ └── Requests/
├── Extensions/ # امتدادات التطبيق
├── Helpers/ # وظائف مساعدة


### نقاط النهاية الرئيسية
- **المصادقة**: `/api/auth/login`, `/api/auth/register/student`
- **التدريبات**: `/api/internships`
- **المهام**: `/api/tasks`
- **التقييمات**: `/api/evaluations`
- **التقارير**: `/api/reports`
- **المراسلات**: `/api/messages`, `/api/notifications`

### الصلاحيات
- **admin**: جميع الصلاحيات
- **teacher**: إدارة التدريبات، المهام، التقييمات
- **supervisor**: إدارة المهام، التقييمات
- **student**: عرض التدريبات والمهام، إنشاء التقارير

### معلومات الاتصال
- **المطور**: فريق تطوير نظام إدارة المتدربين
- **البريد الإلكتروني**: support@internshipmanagement.com
- **الإصدار**: 1.0.0