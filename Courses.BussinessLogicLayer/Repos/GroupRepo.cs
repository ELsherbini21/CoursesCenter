using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore.Metadata.Conventions;

namespace Courses.BussinessLogicLayer.Repos
{
    public class GroupRepo : GenericRepo<Group>, IGroupRepo
    {
        private readonly AppDbContext appDbContext;
        private readonly UserManager<AppUser> userManager;

        public GroupRepo(AppDbContext appDbContext, UserManager<AppUser> userManager) : base(appDbContext)
        {
            this.appDbContext = appDbContext;
            this.userManager = userManager;
        }

        public async Task CreateTeacherOfCourseAutomaticDependingOnUserSignUp(Teacher teacher)
        {
            var getTeacherInfoFromUser = await userManager.FindByIdAsync(teacher.AppUserId);

            var teacherUserName = $"{getTeacherInfoFromUser.UserName}";

            // 1. Check if the Teacher object itself is null
            if (teacher == null)
            {
                // Log the error or throw a more specific exception
                throw new ArgumentNullException(nameof(teacher), "Teacher object passed to repository for group creation is null.");
            }

            // 2. Add null checks for any property you use to set the new group's properties.
            // Example: If you are using the Teacher's title/subject to name the group:
            if (string.IsNullOrEmpty(teacherUserName)) // Assuming 'Title' is the property used
            {
                // Log a warning or handle the missing data gracefully
                // For now, let's assume Title should not be null.
                throw new InvalidOperationException("Cannot create group: Teacher's Title property is null or empty.");
            }

            // Ensure all required properties for GroupOfCoursePerTeacher are correctly set.


            // Add to DB context and save
            appDbContext.Add(teacher);

            appDbContext.SaveChanges();

            var courseName = appDbContext.Courses.FirstOrDefault(c => c.Id == teacher.CourseId).Name;


            appDbContext.SaveChanges();


        }






    }

}



