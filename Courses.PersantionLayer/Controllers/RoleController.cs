using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace Dummy.NewProject.Controllers
{
    // It's highly recommended to secure this controller, usually requiring an Admin role.
    // [Authorize(Roles = "Admin")] 
    public class RoleController : Controller
    {
        private readonly RoleManager<AppRole> roleManager;
        private readonly UserManager<AppUser> userManager;

        public RoleController(RoleManager<AppRole> roleManager, UserManager<AppUser> userManager)
        {
            this.roleManager = roleManager;
            this.userManager = userManager;
        }

        // GET: /Role/Create - Displays the role creation dashboard and lists existing roles.
        public IActionResult Create()
        {
            // Pass existing roles to the view for display
            // We use ToList() to execute the query immediately.
            return View();
        }

        // POST: /Role/Create - Handles the form submission for creating a new role.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CreateRoleViewModel model)
        {
            if (ModelState.IsValid)
            {
                // Check if the role already exists to prevent duplication
                if (await roleManager.RoleExistsAsync(model.RoleName))
                {
                    ModelState.AddModelError("RoleName", "A role with this name already exists.");
                }
                else
                {
                    // Create the new IdentityRole object
                    var identityRole = new AppRole { Name = model.RoleName };

                    var result = await roleManager.CreateAsync(identityRole);

                    if (result.Succeeded)
                    {
                        TempData["SuccessMessage"] = $"Role '{model.RoleName}' created successfully.";
                        // Redirect to the GET action to clear the form and display the updated list
                        return RedirectToAction(nameof(Create));
                    }

                    // If creation failed, add errors to ModelState
                    foreach (var error in result.Errors)
                    {
                        ModelState.AddModelError(string.Empty, error.Description);
                    }
                }
            }

            // If we failed, repopulate the list of roles and return the view with model errors
            ViewBag.Roles = roleManager.Roles.ToList();
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteRole([FromBody] DeleteRoleRequest request)
        {
            try
            {
                if (string.IsNullOrEmpty(request?.Id))
                    return Json(new { success = false, message = "Invalid role ID." });

                var role = await roleManager.FindByIdAsync(request.Id);

                if (role == null)
                    return Json(new { success = false, message = $"Role not found." });

                var usersInThisRole = await userManager.GetUsersInRoleAsync(role.Name);

                // FIX: Check if there ARE users (not if there are 0)
                if (usersInThisRole.Any())
                    return Json(new { success = false, message = $"Cannot delete {role.Name}. There are {usersInThisRole.Count} user(s) assigned to this role." });

                var result = await roleManager.DeleteAsync(role);

                if (result.Succeeded)
                    return Json(new { success = true, message = $"Role '{role.Name}' deleted successfully!" });
                else
                    return Json(new { success = false, message = "Failed to delete role. " + string.Join(", ", result.Errors.Select(e => e.Description)) });
            }
            catch (Exception ex)
            {
                // Log the exception
                // _logger.LogError(ex, "Error deleting role {RoleId}", request.Id);
                return Json(new { success = false, message = "An unexpected error occurred while deleting the role." });
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRole([FromBody] EditRoleRequest request)
        {
            try
            {
                // Validate input
                if (string.IsNullOrEmpty(request?.Id) || string.IsNullOrWhiteSpace(request?.NewRoleName))
                    return Json(new { success = false, message = "Invalid request. Role ID and new name are required." });

                // Find the role by ID
                var role = await roleManager.FindByIdAsync(request.Id);

                if (role == null)
                    return Json(new { success = false, message = "Role not found." });

                // Check if the new role name already exists (excluding current role)
                var existingRole = await roleManager.FindByNameAsync(request.NewRoleName);

                if (existingRole != null && existingRole.Id != request.Id)
                    return Json(new { success = false, message = $"A role with the name '{request.NewRoleName}' already exists." });

                // Store old name for message
                var oldRoleName = role.Name;

                // Update the role name
                role.Name = request.NewRoleName;
                role.NormalizedName = request.NewRoleName.ToUpper();

                var result = await roleManager.UpdateAsync(role);

                if (result.Succeeded)
                    return Json(new { success = true, message = $"Role '{oldRoleName}' has been successfully updated to '{request.NewRoleName}'!" });
                else
                    return Json(new { success = false, message = "Failed to update role. " + string.Join(", ", result.Errors.Select(e => e.Description)) });
            }
            catch (Exception ex)
            {
                // Log the exception
                // _logger.LogError(ex, "Error editing role {RoleId}", request.Id);
                return Json(new { success = false, message = "An unexpected error occurred while updating the role." });
            }
        }
    }
}

