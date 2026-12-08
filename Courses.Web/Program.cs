using Courses.Web.Extensions;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

// Creating and filling the database automatically is only wanted on a developer's machine.
if (app.Environment.IsDevelopment())
    await app.MigrateAndSeedAsync();

app.ConfigureRequestPipeline();
app.Run();
