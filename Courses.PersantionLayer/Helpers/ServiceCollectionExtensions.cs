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
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Add controllers and views
            services.AddControllersWithViews();

            // Register Data Context
            services.AddDbContext<AppDbContext>(options =>
            {
                // Use the connection string from configuration
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection"), sqloption =>
                {
                    sqloption.EnableRetryOnFailure(
                            maxRetryCount: 5,
                            maxRetryDelay: TimeSpan.FromSeconds(10),
                            errorNumbersToAdd: null
                        );
                });
                options.UseLazyLoadingProxies(); // Use lazy loading proxies
            });

            // Register Identity Services for AppUser and AppRole
            services.AddIdentity<AppUser, AppRole>(options =>
            {
                // Identity Configuration
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireUppercase = true;
                options.Password.RequireNonAlphanumeric = true;
                options.Password.RequiredLength = 8;
                options.User.RequireUniqueEmail = true;
            })
            .AddEntityFrameworkStores<AppDbContext>()
            .AddDefaultTokenProviders();

            // Here CongigureApplicationCookie => here i use defulat scheme .
            services.ConfigureApplicationCookie(options =>
            {
                options.LoginPath = "/Account/SignIn";

                options.AccessDeniedPath = "/Home/AccessDenied";

                options.ExpireTimeSpan = TimeSpan.FromMinutes(300);

                options.SlidingExpiration = true;
            });



            services.AddSignalR();


            // MANDATORY: Add Authorization Service
            services.AddAuthorization();

            // Register Custom Repositories and Unit of Work (The Application's Logic)
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IQuestionRepo, QuestionRepo>();

            services.AddScoped<IGroupRepo, GroupRepo>();

            services.AddScoped<IFileUploadService, FileUploadService>();

            services.AddScoped<IChatService, ChatService>();

            // Add more repos here
            services.AddScoped<PictureSettings, PictureSettings>();


            return services;
        }
    }
}
