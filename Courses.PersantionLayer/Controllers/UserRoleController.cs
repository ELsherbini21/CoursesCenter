using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Dummy.NewProject.Controllers
{
    // Restrict access to this administration feature to users in the "Admin" role
    [Authorize(Roles = "Admin")]
    public class UserRoleController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly RoleManager<AppRole> roleManager;

        public UserRoleController(UserManager<AppUser> userManager, RoleManager<AppRole> roleManager)
        {
            this.userManager = userManager;
            this.roleManager = roleManager;
        }

        // -------------------------------------------------------------------
        // GET: /UserRole/UsersList (The entry point for role assignment)
        // -------------------------------------------------------------------
        [HttpGet]
        public async Task<IActionResult> UsersList()
        {
            var allUsers = userManager.Users.ToList();

            var viewModelList = new List<UserRoleSummaryViewModel>();

            foreach (var user in allUsers)
            {
                var roles = await userManager.GetRolesAsync(user);

                viewModelList.Add(new UserRoleSummaryViewModel
                {
                    Id = user.Id,
                    FirstName = user.FirstName,
                    LastName = user.LastName,
                    UserName = user.UserName,
                    Email = user.Email,
                    CurrentRoles = roles
                });
            }

            // Now return the list of summary view models
            return View(viewModelList);
        }
        // -------------------------------------------------------------------
        // GET: /UserRole/ManageRoles/{userId} (Displays the role assignment form)
        // -------------------------------------------------------------------
        public async Task<IActionResult> ManageRoles(string userId)
        {
            // 1. Validate User ID presence
            if (string.IsNullOrEmpty(userId))
            {
                TempData["ErrorMessage"] = "No user ID was specified for role management.";
                return RedirectToAction(nameof(UsersList));
            }

            var user = await userManager.FindByIdAsync(userId);

            // 2. Validate User existence
            if (user == null)
            {
                TempData["ErrorMessage"] = $"User with ID '{userId}' not found.";
                return RedirectToAction(nameof(UsersList));
            }

            // 3. Gather Roles and User's current assignments
            var allSystemRoles = roleManager.Roles.ToList();
            var userCurrentRoleNames = await userManager.GetRolesAsync(user);

            // 4. Build the ViewModel
            var viewModel = new UserRolesViewModel
            {
                UserId = user.Id,
                UserName = user.UserName,
                AllRoles = allSystemRoles.Select(role => new RoleAssignmentItem
                {
                    RoleId = role.Id,
                    RoleName = role.Name,
                    // Set IsSelected based on the user's current roles
                    IsSelected = userCurrentRoleNames.Contains(role.Name)
                }).ToList()
            };

            return View(viewModel);
        }

        // -------------------------------------------------------------------
        // POST: /UserRole/ManageRoles (Handles saving role changes)
        // -------------------------------------------------------------------
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ManageRoles(UserRolesViewModel model, string SelectedRoleId)
        {

            var user = await userManager.FindByIdAsync(model.UserId);

            if (user == null)
            {
                TempData["ErrorMessage"] = $"User with ID '{model.UserId}' not found.";
                return RedirectToAction(nameof(UsersList));
            }

            if (string.IsNullOrEmpty(SelectedRoleId))
            {
                TempData["ErrorMessage"] = "Please select a role.";
                return RedirectToAction(nameof(ManageRoles), new { userId = user.Id });
            }

            // Get the role name from posted list
            var selectedRoleName = model.AllRoles
                                        .FirstOrDefault(r => r.RoleId == SelectedRoleId)?
                                        .RoleName;

            if (selectedRoleName == null)
            {
                TempData["ErrorMessage"] = "Invalid role selected.";
                return RedirectToAction(nameof(ManageRoles), new { userId = user.Id });
            }

            var userRoles = await userManager.GetRolesAsync(user);

            // Remove all roles (because now we are single-selection)
            if (userRoles.Any())
                await userManager.RemoveFromRolesAsync(user, userRoles);

            // Assign new role
            await userManager.AddToRoleAsync(user, selectedRoleName);

            TempData["SuccessMessage"] = $"User '{user.UserName}' assigned to role '{selectedRoleName}'.";

            return RedirectToAction(nameof(ManageRoles), new { userId = user.Id });
        }

    }
}