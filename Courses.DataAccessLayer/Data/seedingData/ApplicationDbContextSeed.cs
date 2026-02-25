using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace Courses.PersantionLayer.Helper
{
    // ... (rest of the ApplicationDbContextSeed class remains the same)
    public class ApplicationDbContextSeed
    {
        // Static list of cities to be seeded
        private static readonly List<string> CitiesOfEgypt = new List<string>()
        {
            "Cairo", "Giza", "Alexandria", "Aswan", "Asyut", "Beheira", "Beni Suef",
            "Dakahlia", "Damietta", "Faiyum", "Gharbia", "Ismailia", "Kafr El Sheikh",
            "Luxor", "Matruh", "Minya", "Monufia", "New Valley (Al Wadi Al Jadid)",
            "North Sinai", "Port Said", "Qalyubia", "Qena", "Red Sea (Al Bahr Al Ahmar)",
            "Sharqia", "Sohag", "South Sinai", "Suez"
        };

        // Default credentials for the initial Admin user
        private const string DefaultAdminEmail = "admin@gmail.com";

        private const string DefaultAdminPassword = "AdminPassword123@";

        private const string DefaultAdminUsername = "First_admin";

        private const string AdminRoleName = "Admin";

        private const string TeacherRoleName = "Teacher";

        private const string StudentRoleName = "Student";

        public static string GetTeacherName { get => TeacherRoleName; }

        public static string GetStudentName { get => StudentRoleName; }


        // ... (SeedEssentialsAsync and private methods remain the same) ...

        public static async Task SeedEssentialsAsync(IServiceProvider serviceProvider)
        {
            var logger = serviceProvider.GetRequiredService<ILogger<ApplicationDbContextSeed>>();

            logger.LogInformation("Starting essential data seeding process...");

            var roleManager = serviceProvider.GetRequiredService<RoleManager<AppRole>>();

            var userManager = serviceProvider.GetRequiredService<UserManager<AppUser>>();

            var dbContext = serviceProvider.GetRequiredService<AppDbContext>();

            await SeedCitiesAsync(dbContext, logger);

            await SeedRolesAsync(roleManager, logger);

            await SeedingGroupTablePerEachTeacher(dbContext, logger, userManager);

            await SeedDefaultAdminAsync(dbContext, userManager, roleManager, logger);

            await AddingAdminToAllGroupsByDefault(dbContext, userManager);

            logger.LogInformation("Essential data seeding process complete.");
        }

        private static async Task SeedCitiesAsync(AppDbContext dbContext, ILogger logger)
        { /* ... implementation ... */
            if (dbContext.Cities.Any())
            {
                logger.LogInformation("Cities already present, skipping city seeding.");
                return;
            }
            logger.LogInformation("Starting City Seeding...");
            foreach (var cityName in CitiesOfEgypt)
                dbContext.Cities.Add(new City() { Name = cityName });
            await dbContext.SaveChangesAsync();
            logger.LogInformation($"Successfully seeded {CitiesOfEgypt.Count} cities.");
        }

        private static async Task SeedRolesAsync(RoleManager<AppRole> roleManager, ILogger logger)
        { /* ... implementation ... */
            string[] roleNames = { AdminRoleName, TeacherRoleName, StudentRoleName };
            logger.LogInformation("Starting Identity Role Seeding...");
            foreach (var roleName in roleNames)
            {
                if (await roleManager.FindByNameAsync(roleName) == null)
                {
                    var result = await roleManager.CreateAsync(new AppRole() { Name = roleName });
                    if (result.Succeeded)
                        logger.LogInformation($"Created Role: {roleName}");
                    else
                        logger.LogError($"Failed to create Role {roleName}: {string.Join(", ", result.Errors.Select(e => e.Description))}");
                }
            }
        }

        // Default Admin email
        private static async Task SeedDefaultAdminAsync(AppDbContext appDbContext,
     UserManager<AppUser> userManager,
     RoleManager<AppRole> roleManager,
     ILogger logger)
        {
            const string adminUserFirstName = "admin";
            const string adminUserLastName = "System";
            const string adminUserName = "admin";
            const string adminEmail = DefaultAdminEmail;  // default email .
            const string adminPassword = DefaultAdminPassword; // default password .
            const string adminRoleName = "Admin";
            const int adminAge = 30;
            int defaultCityId = appDbContext.Cities.First().Id;


            try
            {
                logger.LogInformation("Checking if default admin user exists...");

                // Check if admin already exists
                var existingUser = await userManager.FindByEmailAsync(adminEmail);

                if (existingUser != null)
                {
                    logger.LogInformation("Default admin user already exists. Skipping creation.");
                    return;
                }

                // Ensure role exists
                var roleExists = await roleManager.RoleExistsAsync(adminRoleName);

                if (!roleExists)
                {
                    logger.LogWarning($"Role '{adminRoleName}' does not exist. Creating it now...");

                    var roleCreateResult = await roleManager.CreateAsync(new AppRole { Name = adminRoleName });

                    if (!roleCreateResult.Succeeded)
                    {
                        logger.LogError("Failed to create admin role: " +
                                        $"{string.Join(", ", roleCreateResult.Errors.Select(e => e.Description))}");
                        return;
                    }
                }

                logger.LogInformation("Creating default admin user...");

                var adminUser = new AppUser
                {

                    UserName = adminUserName,
                    Email = adminEmail,
                    FirstName = "System",
                    LastName = "Admin",
                    EmailConfirmed = true,

                };
                adminUser.FirstName = adminUserName;
                adminUser.FirstName = adminUserLastName;
                adminUser.IsAgree = true;
                adminUser.CityId = defaultCityId;

                var createUserResult = await userManager.CreateAsync(adminUser, adminPassword);

                appDbContext.SaveChanges();

                if (!createUserResult.Succeeded)
                {
                    logger.LogError("Failed to create admin user: " +
                                    $"{string.Join(", ", createUserResult.Errors.Select(e => e.Description))}");
                    return;
                }

                logger.LogInformation("Assigning admin role...");

                var addRoleResult = await userManager.AddToRoleAsync(adminUser, adminRoleName);

                if (!addRoleResult.Succeeded)
                {
                    logger.LogError("Failed to assign role to admin user: " +
                                    $"{string.Join(", ", addRoleResult.Errors.Select(e => e.Description))}");
                    return;
                }

                logger.LogInformation("Default admin user seeded successfully.");

            }
            catch (DbUpdateException ex)
            {
                logger.LogError("Database FK Error while seeding admin user: " + ex.InnerException?.Message);
            }
            catch (Exception ex)
            {
                logger.LogError("Unexpected error while seeding admin user: " + ex.Message);
            }

        }

        private static async Task SeedingGroupTablePerEachTeacher(AppDbContext appDbContext, ILogger logger, UserManager<AppUser> userManager)
        {
            var listOfTeachers = appDbContext.Teachers.ToList();

            for (int i = 0; i < listOfTeachers.Count; i++)
            {
                int groupId;

                if (!appDbContext.Groups.Any(group => group.TeacherId == listOfTeachers[i].Id))
                {
                    var userFullName = userManager.FindByIdAsync(listOfTeachers[i].AppUserId).Result.UserName;

                    var groupToAdd = new Courses.DataAccessLayer.Models.ChatModels.Group()
                    {
                        GroupName = $"{listOfTeachers[i].Course.Name} / MR :{userFullName} Group",
                        CreatedByUserId = userManager.FindByIdAsync(listOfTeachers[i].AppUserId).Result.Id,
                        TeacherId = listOfTeachers[i].Id,
                        CreatedAt = DateTime.Now,
                        IsActive = true
                    };

                    appDbContext.Add(groupToAdd);

                    appDbContext.SaveChanges();

                    groupId = groupToAdd.Id;

                }
                else
                {
                    groupId = appDbContext.Groups.First(g => g.TeacherId == listOfTeachers[i].Id).Id;
                }

                if (!appDbContext.UserInGroups.Any(uig => uig.GroupId == groupId && uig.AppUserId == listOfTeachers[i].AppUserId))
                {

                    var userInGroup = new UserInGroup()
                    {
                        GroupId = groupId,
                        AppUserId = listOfTeachers[i].AppUserId,
                        IsAdmin = true,
                        JoinedAt = DateTime.Now
                    };

                    appDbContext.UserInGroups.Add(userInGroup);

                    appDbContext.SaveChanges();
                }

            }




            logger.LogInformation($"Successfully seeded Group Per Teacher  .");
        }

        private static async Task AddingAdminToAllGroupsByDefault(AppDbContext appDbContext, UserManager<AppUser> userManager)
        {
            // here i want to get all goups 
            var allGroups = appDbContext.Groups.ToList();

            if (allGroups.Count() > 0)
            {
                var getAdminUser = await userManager.FindByEmailAsync(DefaultAdminEmail);

                if (getAdminUser != null)
                {
                    foreach (var group in allGroups)
                    {
                        // Here i will check if this admin exist in this gropu or not 
                        if (!appDbContext.UserInGroups.Any(userInGroup => userInGroup.AppUserId == getAdminUser.Id && userInGroup.GroupId == group.Id))
                        {
                            var userInGroup = new UserInGroup()
                            {
                                GroupId = group.Id,
                                AppUserId = getAdminUser.Id,
                                IsAdmin = true,
                                JoinedAt = DateTime.Now,
                                UpdatedAt = DateTime.Now
                            };

                            appDbContext.UserInGroups.Add(userInGroup);
                        }
                    }
                    appDbContext.SaveChanges();
                }

            }
        }

    }



}

