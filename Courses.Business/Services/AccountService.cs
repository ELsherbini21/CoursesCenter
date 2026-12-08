using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IAccountService
{
    Task<List<Lookup>> GetCitiesAsync();
    Task<Result<AppUser>> RegisterAsync(SignUpForm form);
    Task<UserProfile?> GetProfileAsync(string userId);
    Task<Result> UpdateProfileAsync(ProfileForm form);
    Task<Result> UpdatePictureAsync(string userId, IFormFile? file);
}

public class AccountService(
    IUnitOfWork unitOfWork,
    UserManager<AppUser> userManager,
    ITeacherService teacherService,
    IFileStorageService fileStorage) : IAccountService
{
    public Task<List<Lookup>> GetCitiesAsync() =>
        unitOfWork.Repo<City>().Query().OrderBy(c => c.Name).Select(c => new Lookup(c.Id, c.Name)).ToListAsync();

    public async Task<Result<AppUser>> RegisterAsync(SignUpForm form)
    {
        // Only these two roles can be chosen. Admins are created by another admin.
        if (form.Role is not (AppRoles.Student or AppRoles.Teacher))
            return Result<AppUser>.Fail("Choose Student or Teacher.");
        if (form.Role == AppRoles.Teacher && form.CourseId is null)
            return Result<AppUser>.Fail("Teachers must choose a course.");
        if (!await unitOfWork.Repo<City>().AnyAsync(c => c.Id == form.CityId))
            return Result<AppUser>.Fail("Choose a city.");

        var user = new AppUser
        {
            UserName = form.UserName.Trim(),
            Email = form.Email.Trim(),
            FirstName = form.FirstName.Trim(),
            LastName = form.LastName.Trim(),
            Age = form.Age,
            PhoneNumber = form.PhoneNumber,
            CityId = form.CityId,
            IsAgree = form.IsAgree
        };

        // Account, role and profile are saved together or not at all.
        await using var transaction = await unitOfWork.BeginTransactionAsync();

        var created = await userManager.CreateAsync(user, form.Password);
        if (!created.Succeeded)
            return Result<AppUser>.Fail(string.Join(" ", created.Errors.Select(e => e.Description)));

        var assigned = await userManager.AddToRoleAsync(user, form.Role);
        if (!assigned.Succeeded)
            return Result<AppUser>.Fail("The role could not be assigned.");

        if (form.Role == AppRoles.Student)
        {
            unitOfWork.Repo<Student>().Add(new Student { AppUserId = user.Id });
            await unitOfWork.SaveChangesAsync();
        }
        else
        {
            var teacher = await teacherService.AssignCourseAsync(user.Id, form.CourseId!.Value);
            if (!teacher.Success) return Result<AppUser>.Fail(teacher.Message);
        }

        await transaction.CommitAsync();
        return Result<AppUser>.Ok(user, "Welcome! Your account is ready.");
    }

    public async Task<UserProfile?> GetProfileAsync(string userId)
    {
        var user = await userManager.Users.AsNoTracking().Include(u => u.City).FirstOrDefaultAsync(u => u.Id == userId);
        if (user is null) return null;

        var role = (await userManager.GetRolesAsync(user)).FirstOrDefault() ?? "No role";
        var courses = role switch
        {
            AppRoles.Teacher => await unitOfWork.Repo<Teacher>().Query()
                .Where(t => t.AppUserId == userId).Select(t => t.Course.Name).ToListAsync(),
            AppRoles.Student => await unitOfWork.Repo<StudentCourse>().Query()
                .Where(sc => sc.Student.AppUserId == userId).Select(sc => sc.Course.Name).ToListAsync(),
            _ => []
        };

        var form = new ProfileForm
        {
            UserId = user.Id,
            FirstName = user.FirstName,
            LastName = user.LastName,
            PhoneNumber = user.PhoneNumber ?? string.Empty,
            Age = user.Age,
            CityId = user.CityId
        };
        return new UserProfile(form, user.FullName, user.UserName!, user.Email!, role, user.City.Name,
            user.ProfilePicturePath, courses);
    }

    public async Task<Result> UpdateProfileAsync(ProfileForm form)
    {
        var user = await userManager.FindByIdAsync(form.UserId);
        if (user is null) return Result.Fail("User not found.");
        if (!await unitOfWork.Repo<City>().AnyAsync(c => c.Id == form.CityId))
            return Result.Fail("Choose a city.");

        user.FirstName = form.FirstName.Trim();
        user.LastName = form.LastName.Trim();
        user.PhoneNumber = form.PhoneNumber;
        user.Age = form.Age;
        user.CityId = form.CityId;

        var result = await userManager.UpdateAsync(user);
        return result.Succeeded ? Result.Ok("Profile saved.") : Result.Fail("The profile could not be saved.");
    }

    public async Task<Result> UpdatePictureAsync(string userId, IFormFile? file)
    {
        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Result.Fail("User not found.");

        var stored = await fileStorage.SaveAsync(file, UploadKind.Avatar);
        if (!stored.Success) return Result.Fail(stored.Message);

        var oldPicture = user.ProfilePicturePath;
        user.ProfilePicturePath = stored.Value!.Url;
        var result = await userManager.UpdateAsync(user);
        if (!result.Succeeded)
        {
            fileStorage.Delete(stored.Value.Url);
            return Result.Fail("The picture could not be saved.");
        }

        fileStorage.Delete(oldPicture);
        return Result.Ok("Picture updated.");
    }
}
