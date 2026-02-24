namespace Dummy.NewProject.Helpers;

using Courses.BussinessLogicLayer.Repos;
using Courses.PersantionLayer.Helper;
using Courses.Web.Hubs;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public static class WebApplicationExtensions
{
    /// <summary>
    /// Configures the application's request pipeline (middleware).
    /// </summary>
    public static WebApplication ConfigureRequestPipeline(this WebApplication app)
    {
        if (app.Environment.IsDevelopment())
        {
            // Use development-specific middleware
        }
        else
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        app.UseStaticFiles();

        app.UseRouting();

        // Authentication and Authorization must be placed after UseRouting
        app.UseAuthentication();

        app.UseAuthorization();

        // Custom asset mapping (assuming these are extension methods you have)
        app.MapStaticAssets();

        app.MapHub<ChatHub>("/chatHub");

        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets(); // Assuming WithStaticAssets is an extension method

        return app;
    }

    /// <summary>
    /// Executes all database seeding logic.
    /// </summary>
    public static async Task SeedDatabaseAsync(this WebApplication app)
    {
        // Create a scope to access scoped services (like DbContext, UserManager, etc.)
        using (var scope = app.Services.CreateScope())
        {
            var serviceProvider = scope.ServiceProvider;

            try
            {
                // Call the static seeding method
                await ApplicationDbContextSeed.SeedEssentialsAsync(serviceProvider);
            }
            catch (Exception ex)
            {
                // Use a generic ILogger for Program/Startup-level errors
                var logger = serviceProvider.GetRequiredService<ILogger<IHost>>();
                logger.LogError(ex, "An error occurred while seeding the database.");
            }
        }
    }
}

