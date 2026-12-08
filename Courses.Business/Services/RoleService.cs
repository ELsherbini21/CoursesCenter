using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IRoleService
{
    Task<List<RoleItem>> GetRolesAsync();
    Task<List<UserRoleItem>> GetUsersAsync();
    Task<Result> CreateAsync(string name);
    Task<Result> RenameAsync(string roleId, string newName);
    Task<Result> DeleteAsync(string roleId);
    Task<Result> SetUserRoleAsync(string userId, string roleName, string actingAdminId);
}

public class RoleService(
    IUnitOfWork unitOfWork,
    RoleManager<AppRole> roleManager,
    UserManager<AppUser> userManager,
    ITeacherService teacherService,
    IChatService chatService) : IRoleService
{
    public async Task<List<RoleItem>> GetRolesAsync()
    {
        var roles = await roleManager.Roles.OrderBy(r => r.Name).ToListAsync();
        var items = new List<RoleItem>();
        foreach (var role in roles)
        {
            var users = await userManager.GetUsersInRoleAsync(role.Name!);
            items.Add(new RoleItem(role.Id, role.Name!, users.Count, AppRoles.All.Contains(role.Name)));
        }

        return items;
    }

    public async Task<List<UserRoleItem>> GetUsersAsync()
    {
        // One query per role instead of one query per user.
        var roleOfUser = new Dictionary<string, string>();
        foreach (var role in await roleManager.Roles.Select(r => r.Name!).ToListAsync())
        {
            foreach (var user in await userManager.GetUsersInRoleAsync(role))
                roleOfUser[user.Id] = role;
        }

        var users = await userManager.Users.OrderBy(u => u.FirstName).ToListAsync();
        return [.. users.Select(u => new UserRoleItem(
            u.Id, u.FullName, u.Email!, roleOfUser.GetValueOrDefault(u.Id, string.Empty), u.ProfilePicturePath))];
    }

    public async Task<Result> CreateAsync(string name)
    {
        name = name?.Trim() ?? string.Empty;
        if (name.Length is < 3 or > 50) return Result.Fail("A role name needs 3 to 50 characters.");
        if (await roleManager.RoleExistsAsync(name)) return Result.Fail("This role already exists.");

        return ToResult(await roleManager.CreateAsync(new AppRole(name)), $"Role '{name}' created.");
    }

    public async Task<Result> RenameAsync(string roleId, string newName)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null) return Result.Fail("Role not found.");
        // The code checks these names, so renaming them would lock people out.
        if (AppRoles.All.Contains(role.Name)) return Result.Fail("Built-in roles cannot be renamed.");

        newName = newName?.Trim() ?? string.Empty;
        if (newName.Length is < 3 or > 50) return Result.Fail("A role name needs 3 to 50 characters.");

        role.Name = newName;
        return ToResult(await roleManager.UpdateAsync(role), "Role renamed.");
    }

    public async Task<Result> DeleteAsync(string roleId)
    {
        var role = await roleManager.FindByIdAsync(roleId);
        if (role is null) return Result.Fail("Role not found.");
        if (AppRoles.All.Contains(role.Name)) return Result.Fail("Built-in roles cannot be deleted.");
        if ((await userManager.GetUsersInRoleAsync(role.Name!)).Count > 0)
            return Result.Fail("This role still has users.");

        return ToResult(await roleManager.DeleteAsync(role), "Role deleted.");
    }

    /// <summary>A user has one role. Changing it also keeps the Student and Teacher tables correct.</summary>
    public async Task<Result> SetUserRoleAsync(string userId, string roleName, string actingAdminId)
    {
        if (userId == actingAdminId) return Result.Fail("You cannot change your own role.");

        var user = await userManager.FindByIdAsync(userId);
        if (user is null) return Result.Fail("User not found.");
        var role = await roleManager.FindByNameAsync(roleName ?? string.Empty);
        if (role is null) return Result.Fail("Role not found.");

        var current = await userManager.GetRolesAsync(user);
        if (current.Count == 1 && current[0] == role.Name) return Result.Ok("Nothing to change.");

        await using var transaction = await unitOfWork.BeginTransactionAsync();

        // 1. Clean up what the old role owned. Returning early rolls the transaction back.
        if (current.Contains(AppRoles.Teacher))
        {
            var removed = await teacherService.RemoveByUserAsync(userId);
            if (!removed.Success) return removed;
        }
        if (current.Contains(AppRoles.Student))
        {
            var student = await unitOfWork.Repo<Student>().Query().FirstOrDefaultAsync(s => s.AppUserId == userId);
            if (student is not null)
            {
                if (await unitOfWork.Repo<StudentCourse>().AnyAsync(sc => sc.StudentId == student.Id)
                    || await unitOfWork.Repo<StudentExam>().AnyAsync(se => se.StudentId == student.Id))
                    return Result.Fail("This student has enrollments or exam results. Delete the student instead.");

                unitOfWork.Repo<Student>().Remove(student);
                await unitOfWork.SaveChangesAsync();
            }
        }
        if (current.Contains(AppRoles.Admin))
            await chatService.RemoveFromAllGroupsAsync(userId);

        // 2. Swap the role.
        if (current.Count > 0)
        {
            var removedRoles = await userManager.RemoveFromRolesAsync(user, current);
            if (!removedRoles.Succeeded) return ToResult(removedRoles, string.Empty);
        }
        var added = await userManager.AddToRoleAsync(user, role.Name!);
        if (!added.Succeeded) return ToResult(added, string.Empty);

        // 3. Create what the new role needs. A teacher gets a profile when a course is assigned.
        if (role.Name == AppRoles.Student && !await unitOfWork.Repo<Student>().AnyAsync(s => s.AppUserId == userId))
        {
            unitOfWork.Repo<Student>().Add(new Student { AppUserId = userId });
            await unitOfWork.SaveChangesAsync();
        }
        if (role.Name == AppRoles.Admin)
            await chatService.AddToAllGroupsAsync(userId);

        // Makes the user's sign-in cookie reload the new role.
        await userManager.UpdateSecurityStampAsync(user);
        await transaction.CommitAsync();

        var hint = role.Name == AppRoles.Teacher ? " Assign a course on the Teachers page." : string.Empty;
        return Result.Ok($"{user.FullName} is now {role.Name}.{hint}");
    }

    private static Result ToResult(IdentityResult result, string successMessage) =>
        result.Succeeded
            ? Result.Ok(successMessage)
            : Result.Fail(string.Join(" ", result.Errors.Select(e => e.Description)));
}
