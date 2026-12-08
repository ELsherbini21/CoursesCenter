using Courses.DataAccess;
using Courses.DataAccess.Seeding;
using Courses.Web.Hubs;
using Microsoft.EntityFrameworkCore;

namespace Courses.Web.Extensions;

public static class WebApplicationExtensions
{
    public static async Task MigrateAndSeedAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<AppDbContext>().Database.MigrateAsync();

        var password = app.Configuration["Seed:DefaultPassword"]
            ?? throw new InvalidOperationException("Setting 'Seed:DefaultPassword' is missing.");
        await scope.ServiceProvider.GetRequiredService<DbSeeder>().SeedAsync(password);
    }

    public static void ConfigureRequestPipeline(this WebApplication app)
    {
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseHttpsRedirection();

        // Same number and date format on every machine, so form values are read correctly.
        app.UseRequestLocalization("en-US");

        app.Use(async (context, next) =>
        {
            context.Response.Headers.XContentTypeOptions = "nosniff";
            context.Response.Headers.XFrameOptions = "DENY";
            await next();
        });

        // UseStaticFiles also serves files uploaded while the app is running.
        app.UseStaticFiles();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.UseRateLimiter();

        app.MapHub<ChatHub>("/chatHub");
        app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
    }
}
