// Use global usings or direct using statements 
// Note: Assumed these classes exist and their using statements are necessary

using Courses.DataAccessLayer;
using Dummy.NewProject.Helpers;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// =========================================================================
// 1. Service Configuration (Moved to Extension Method)
// =========================================================================
builder.Services.AddApplicationServices(builder.Configuration);

// =========================================================================
// 2. Build and Seeding Execution
// =========================================================================

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await dbContext.Database.MigrateAsync();
}


await app.SeedDatabaseAsync(); // New streamlined seeding method

// =========================================================================
// 3. Request Pipeline Configuration (Moved to Extension Method)
// =========================================================================

app.ConfigureRequestPipeline();

app.Run();