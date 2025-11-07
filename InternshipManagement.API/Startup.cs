//using System.Text;
//using InternshipManagement.API.Data.Context;
//using InternshipManagement.API.Services;
//using InternshipManagement.API.Services.Implementations;
//using InternshipManagement.API.Services.Interfaces;
//using Microsoft.AspNetCore.Authentication.JwtBearer;
//using Microsoft.AspNetCore.Builder;
//using Microsoft.AspNetCore.Hosting;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.IdentityModel.Tokens;

//namespace InternshipManagement.API
//{
//    public class Startup
//    {
//        public Startup(IConfiguration configuration)
//        {
//            Configuration = configuration;
//        }

//        public IConfiguration Configuration { get; }

//        public void ConfigureServices(IServiceCollection services)
//        {
//            // إضافة إعدادات JWT من appsettings
//            var jwtSettings = Configuration.GetSection("JwtSettings");
            
//             // تسجيل خدمات قاعدة البيانات
//    services.AddSingleton<ApplicationDbContext>(provider => 
//        new ApplicationDbContext(Configuration));
    
//    // تسجيل خدمات المصادقة
//    services.AddScoped<IAuthService, AuthService>();
    
//    // تسجيل خدمات المستخدمين
//    services.AddScoped<IUserService, UserService>();
    
//    // تسجيل خدمات التدريبات والمهام
//    services.AddScoped<IInternshipService, InternshipService>();
//    services.AddScoped<ITaskService, TaskService>();
//    services.AddScoped<IEvaluationService, EvaluationService>();
//    services.AddScoped<IReportService, ReportService>();
//    services.AddScoped<ISiteVisitService, SiteVisitService>();
    
//    // تسجيل خدمات الاتصال
//    services.AddScoped<IMessageService, MessageService>();
//    services.AddScoped<INotificationService, NotificationService>();
    
//    // تسجيل خدمات أخرى
//    services.AddScoped<ISkillService, SkillService>();
//    services.AddScoped<ISystemSettingService, SystemSettingService>();
    

//            // تكوين JWT Authentication
//            var key = Encoding.ASCII.GetBytes(jwtSettings["Key"] ?? "ThisIsASecretKeyForJWTAuthenticationInInternshipManagementSystem2025!@#");
            
//            services.AddAuthentication(x =>
//            {
//                x.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
//                x.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
//            })
//            .AddJwtBearer(x =>
//            {
//                x.RequireHttpsMetadata = false;
//                x.SaveToken = true;
//                x.TokenValidationParameters = new TokenValidationParameters
//                {
//                    ValidateIssuerSigningKey = true,
//                    IssuerSigningKey = new SymmetricSecurityKey(key),
//                    ValidateIssuer = true,
//                    ValidateAudience = true,
//                    ValidIssuer = jwtSettings["Issuer"],
//                    ValidAudience = jwtSettings["Audience"],
//                    ClockSkew = TimeSpan.Zero
//                };
//            });

//            // دعم CORS
//            services.AddCors(options =>
//            {
//                options.AddPolicy("AllowAll",
//                    builder => builder.AllowAnyOrigin()
//                                      .AllowAnyMethod()
//                                      .AllowAnyHeader()
//                                      .AllowCredentials());
//            });

//            // تكوين MVC
//            services.AddMvc().SetCompatibilityVersion(CompatibilityVersion.Version_2_1);
//        }

//        public void Configure(IApplicationBuilder app, IHostingEnvironment env)
//{
//    if (env.IsDevelopment())
//    {
//        app.UseDeveloperExceptionPage();
//    }

//    // تفعيل CORS
//    app.UseCors("AllowAll");

//    // تفعيل المصادقة والتصريح
//    app.UseAuthentication();

//    // نقطة نهاية صحية
//    app.Run(async (context) =>
//    {
//        if (context.Request.Path.Value == "/health")
//        {
//            var db = app.ApplicationServices.GetService<ApplicationDbContext>();
//            bool isConnected = await db.CheckDatabaseConnectionAsync();
            
//            context.Response.ContentType = "application/json";
//            await context.Response.WriteAsync($"{{\"status\": \"{(isConnected ? "healthy" : "unhealthy")}\", \"database\": \"{(isConnected ? "connected" : "disconnected")}\"}}");
//        }
//    });

//    // استخدامSwagger
//    app.UseSwagger();
//    app.UseSwaggerUI(c =>
//    {
//        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Internship Management API v1");
//        c.RoutePrefix = string.Empty; // جعل Swagger في المسار الجذري
//    });

//    // استخدام المسارات
//    app.UseMvc();
//}
//    }
//}