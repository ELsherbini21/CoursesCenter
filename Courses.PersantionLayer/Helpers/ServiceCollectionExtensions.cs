using Courses.BusinessLogicLayer.Services.Chat;
using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Interfaces.Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Repos;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Dummy.NewProject.Helpers
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // ========================================
            // 1. MVC Configuration
            // ========================================
            services.AddControllersWithViews();

            // ========================================
            // 2. Database Configuration
            // ========================================
            services.AddDatabaseServices(configuration);

            // ========================================
            // 3. Identity & Authentication
            // ========================================
            services.AddIdentityServices();

            // ========================================
            // 4. SignalR for Real-time Communication
            // ========================================
            services.AddSignalR();

            // ========================================
            // 5. Authorization
            // ========================================
            services.AddAuthorization();

            // ========================================
            // 6. Application Services & Repositories
            // ========================================
            services.AddRepositories();
            services.AddBusinessServices();

            return services;
        }

        // ========================================
        // Database Services Configuration
        // ========================================
        private static IServiceCollection AddDatabaseServices(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

            services.AddDbContext<AppDbContext>(options =>
            {
      


                // Enable sensitive data logging in development only
#if DEBUG
                options.EnableSensitiveDataLogging();
                options.EnableDetailedErrors();
#endif
            });

            return services;
        }

        // ========================================
        // Identity Services Configuration
        // ========================================
        private static IServiceCollection AddIdentityServices(this IServiceCollection services)
        {
            services.AddIdentity<AppUser, AppRole>(options =>
            {
                // Password requirements
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
                options.Password.RequiredUniqueChars = 1;

                // User requirements
                options.User.RequireUniqueEmail = true;

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // Sign-in requirements
                options.SignIn.RequireConfirmedEmail = false;
                options.SignIn.RequireConfirmedPhoneNumber = false;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // Cookie configuration
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/SignIn";
                options.LogoutPath = "/Account/SignOut";
                options.AccessDeniedPath = "/Home/AccessDenied";
                options.ExpireTimeSpan = TimeSpan.FromHours(5);
                options.SlidingExpiration = true;
                options.Cookie.HttpOnly = true;
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
                options.Cookie.SameSite = SameSiteMode.Strict;
            });

            return services;
        }

        // ========================================
        // Repository Pattern Configuration
        // ========================================
        private static IServiceCollection AddRepositories(this IServiceCollection services)
        {
            // Unit of Work pattern
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Specialized repositories
            services.AddScoped<IQuestionRepo, QuestionRepo>();
            services.AddScoped<IGroupRepo, GroupRepo>();

            return services;
        }

        // ========================================
        // Business Services Configuration
        // ========================================
        private static IServiceCollection AddBusinessServices(this IServiceCollection services)
        {
            // File services
            services.AddScoped<IFileUploadService, FileUploadService>();
            services.AddScoped<PictureSettings>();

            // Chat services
            services.AddScoped<IChatService, ChatService>();

            return services;
        }
    }
}