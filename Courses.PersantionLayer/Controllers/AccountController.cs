using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Courses.PersantionLayer.Helper;
using Dummy.NewProject.Helpers;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Security.Claims;
using System.Text.RegularExpressions;

namespace Dummy.NewProject.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<AppUser> userManager;
        private readonly SignInManager<AppUser> signInManager;
        private readonly RoleManager<AppRole> roleManager;
        private readonly IUnitOfWork unitOfWork;
        private readonly IGroupRepo groupOfCoursesRepo;
        private readonly PictureSettings pictureSettings;

        // Constants for robust redirection
        private const string HomeAction = "Index";
        private const string HomeController = "Home";

        public AccountController(UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            RoleManager<AppRole> roleManager,
            IUnitOfWork unitOfWork, IGroupRepo groupOfCoursesRepo,
            PictureSettings pictureSettings)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.roleManager = roleManager;
            this.unitOfWork = unitOfWork;
            this.groupOfCoursesRepo = groupOfCoursesRepo;
            this.pictureSettings = pictureSettings;
        }


        #region Sign In 
        // Inside your Authentication/Account Controller

        // Assume you have constants for redirection:
        // private const string HomeAction = "Index";
        // private const string HomeController = "Home";

        // --- GET: Sign In ---
        public IActionResult SignIn()
        {
            // Redirect authenticated users away from the login page
            if (User.Identity.IsAuthenticated)
            {
                // NOTE: Ensure your HomeAction and HomeController constants are defined
                return RedirectToAction(HomeAction, HomeController);
            }
            return View();
        }

        // --- POST: Sign In ---
        [HttpPost]
        [ValidateAntiForgeryToken] // Recommended security practice
        public async Task<IActionResult> SignIn(SignInViewModel signInViewModel)
        {
            // 1. Check for client-side (model) validation errors
            if (!ModelState.IsValid)
            {
                // Return view to show model errors next to the inputs
                return View(signInViewModel);
            }

            // 2. Attempt to find user by email
            var user = await userManager.FindByEmailAsync(signInViewModel.Email);

            // Use a generic error message for security reasons (don't reveal if the email or password was wrong)
            const string generalErrorMessage = "Invalid login attempt. Please check your email and password.";

            if (user == null)
            {
                // Add the message to ViewData so the JavaScript can display it as a toast/pop-up
                ViewData["ErrorMessage"] = generalErrorMessage;
                // Optionally add a model error for display, but ViewData is better for a toast.
                ModelState.AddModelError(string.Empty, generalErrorMessage);
                return View(signInViewModel);
            }

            // 3. Attempt password sign-in
            var result = await signInManager.PasswordSignInAsync(
                user,
                signInViewModel.Password,
                signInViewModel.RememberMe,
                lockoutOnFailure: false // Set to true to enable account lockout after failed attempts
            );

            if (result.Succeeded)
            {
                // Successful sign-in, redirect to Home Page
                return RedirectToAction("Profile", new { id = user.Id });
            }

            // 4. Handle Sign-in Failures
            if (result.IsLockedOut)
            {
                ViewData["ErrorMessage"] = "Account locked out due to too many failed login attempts. Please try again later.";
            }
            else if (result.RequiresTwoFactor)
            {
                // Redirect to a 2FA confirmation page
                return RedirectToAction("TwoFactorAuthConfirmation");
            }
            else if (result.IsNotAllowed)
            {
                // User may need to confirm email first
                ViewData["ErrorMessage"] = "Login not allowed. You may need to confirm your email address.";
            }
            else
            {
                // General failure (incorrect password)
                ViewData["ErrorMessage"] = generalErrorMessage;
            }

            // Ensure the model error is added for consistency, although the ViewData will trigger the toast.
            ModelState.AddModelError(string.Empty, (string)ViewData["ErrorMessage"]);

            return View(signInViewModel);
        }
        #endregion


        #region Sign Up
        // --- Sign Up ---
        public IActionResult SignUp()
        {
            // Ensure no authenticated user tries to sign up again
            if (User.Identity.IsAuthenticated)
            {
                return RedirectToAction(HomeAction, HomeController);
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignUp(SignUpViewModel signUpViewModel)
        {
            // --- SERVER-SIDE CONDITIONAL VALIDATION ---
            // 1. Get the Role Name using the submitted RoleId
            var selectedRole = await roleManager.FindByIdAsync(signUpViewModel.RoleId);

            string roleName = selectedRole?.Name;

            // 2. Check if CourseId is required (only for Teachers)
            if (roleName != null && roleName.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                if (signUpViewModel.CourseId is null)
                {
                    // Add a specific model error for the Course field
                    ModelState.AddModelError(nameof(signUpViewModel.CourseId), "Teachers must select a Course.");
                }
            }

            // Check if the model is valid (includes the new conditional error)
            if (!ModelState.IsValid)
            {
                // Must repopulate SelectLists before returning the View
                // (You may need a helper method to do this outside the view for the controller)
                return View(signUpViewModel);
            }
            // ------------------------------------------

            // 3. Check if the UserName/Email is already taken (Fix: Check by UserName or Email, not just Email)
            var userByUserName = await userManager.FindByNameAsync(signUpViewModel.UserName);

            var userByUserEmail = await userManager.FindByEmailAsync(signUpViewModel.Email);

            if (userByUserName != null)
            {
                ModelState.AddModelError(nameof(signUpViewModel.UserName), "Username is already taken.");
                return View(signUpViewModel);
            }
            if (userByUserEmail != null)
            {
                ModelState.AddModelError(nameof(signUpViewModel.Email), "Email is already registered.");
                return View(signUpViewModel);
            }

            // 4. Create the Identity User
            var identityUser = new AppUser
            {
                FirstName = signUpViewModel.FirstName,
                LastName = signUpViewModel.LastName,
                UserName = signUpViewModel.UserName,
                Email = signUpViewModel.Email,
                Age = signUpViewModel.Age,
                PhoneNumber = signUpViewModel.PhoneNumber,
                CityId = signUpViewModel.CityId,
                IsAgree = signUpViewModel.IsAgree
                // CourseId is now nullable in ViewModel, save as nullable or default based on AppUser structure
            };


            var dd = signUpViewModel.CourseId != null ? signUpViewModel.CourseId : (int?)null;

            var result = await userManager.CreateAsync(identityUser, signUpViewModel.Password);

            if (result.Succeeded)
            {
                // 5. Assign Role (using the retrieved role name)
                var resultOfAssigning = await userManager.AddToRoleAsync(identityUser, roleName);

                if (resultOfAssigning.Succeeded)
                {


                    if (roleName.ToLower() == ApplicationDbContextSeed.GetTeacherName.ToLower())
                    {
                        var teacherToAdd = new Teacher() { AppUserId = identityUser.Id, CourseId = signUpViewModel.CourseId.Value };

                        await groupOfCoursesRepo.CreateTeacherOfCourseAutomaticDependingOnUserSignUp(teacherToAdd);

                    }

                    else if (roleName.ToLower() == ApplicationDbContextSeed.GetStudentName.ToLower())
                        unitOfWork.Repo<Student>().Add(new Student() { AppUserId = identityUser.Id });

                    unitOfWork.Commit();

                    // 6. SUCCESS: Automatically log the user in
                    await signInManager.SignInAsync(identityUser, isPersistent: false);

                    // 7. Redirect to the Home Page
                    return RedirectToAction(HomeAction, HomeController);
                }
                else
                {
                    // Handle role assignment failure (shouldn't happen if RoleManager is configured)
                    ModelState.AddModelError(string.Empty, "Account created, but failed to assign role. Please contact support.");
                    // Optionally, delete the user created in step 4 here to prevent orphaned accounts.
                    // await userManager.DeleteAsync(identityUser); 
                }
            }

            // 8. Registration failed - add errors to ModelState
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            // Must repopulate SelectLists before returning the View
            return View(signUpViewModel);
        }
        #endregion

        [Authorize]
        // --- Sign Out ---
        [HttpPost] // SignOut should generally be a POST to prevent CSRF
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SignOut()
        {
            // Clear the authentication cookie
            await signInManager.SignOutAsync();

            // Redirect to the Sign In page after signing out
            return RedirectToAction(nameof(SignIn));
        }


        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Profile(string id = null)
        {
            // 1. Determine the User ID
            string userIdToLoad;

            // If an ID is not provided, load the currently logged-in user's profile
            if (string.IsNullOrEmpty(id))
            {
                if (!User.Identity.IsAuthenticated)
                {
                    // Redirect unauthenticated users to login
                    return RedirectToAction("SignIn");
                }
                userIdToLoad = User.FindFirstValue(ClaimTypes.NameIdentifier);
            }
            else
            {
                // If an ID is provided (e.g., by an Admin), use that ID
                userIdToLoad = id;
            }

            // 2. Fetch the User and check if they exist
            // Note: Using the Identity methods ensures data integrity
            var appUser = await userManager.FindByIdAsync(userIdToLoad);

            if (appUser == null)
            {
                return NotFound();
            }

            // 3. Fetch related data (Role, City, Course(s))

            // Get the single role name
            var roles = await userManager.GetRolesAsync(appUser);

            string roleName = roles.FirstOrDefault() ?? "Unassigned";

            // Get City Name
            var city = unitOfWork.Repo<City>().GetById(appUser.CityId);
            string cityName = city?.Name ?? "Unknown Location";

            // Initialize lists/variables for course data
            string taughtCourseName = null;
            var studentCourses = new List<string>();

            // 4. Conditional Course Data Loading
            if (roleName.Equals("Teacher", StringComparison.OrdinalIgnoreCase))
            {
                var teacher = unitOfWork.Repo<Teacher>().GetAll().First(teacher => teacher.AppUserId == userIdToLoad);

                // Load the single Taught Course
                if (teacher.CourseId != 0)
                {
                    var taughtCourse = unitOfWork.Repo<Course>().GetAll().First(c => c.Id == teacher.CourseId);

                    taughtCourseName = taughtCourse.Name;
                }
            }
            else if (roleName.Equals("Student", StringComparison.OrdinalIgnoreCase))
            {
                var student = unitOfWork.Repo<Student>().GetAll().First(stud => stud.AppUserId == appUser.Id);
                // Load all enrolled courses via the Join Table
                // This requires a special query using the UnitOfWork/Repository pattern, 
                // often involving LINQ or a specific method in your Course/User repository.

                // Assuming your IUnitOfWork can handle a join query:
                var enrolledCourses = unitOfWork.Repo<StudentsCuorses>()
                                                 .GetAll()
                                                 .Where(studCourse => studCourse.StudentId == student.Id)
                                                 .Select(auc => auc.Course.Name) // Assuming AppUserCourse has a navigation property to Course
                                                 .ToList();

                // If the repository cannot handle the .Select(auc => auc.Course.Name) directly, 
                // you might need to fetch AppUserCourse objects, then iterate and load Course entities:

                /*
                var appUserCourses = _unitOfWork.Repo<AppUserCourse>().Find(auc => auc.AppUserId == userIdToLoad).ToList();
                foreach (var auc in appUserCourses)
                {
                    var course = _unitOfWork.Repo<Course>().GetById(auc.CourseId);
                    if (course != null)
                    {
                        studentCourses.Add(course.Name);
                    }
                }
                */

                // Using the first, assumed, efficient method:
                studentCourses = enrolledCourses;
            }


            // 5. Map the data to the ViewModel
            var viewModel = new UserProfileViewModel
            {
                UserId = appUser.Id,
                UserName = appUser.UserName,
                FirstName = appUser.FirstName,
                LastName = appUser.LastName,
                Email = appUser.Email,
                PhoneNumber = appUser.PhoneNumber,
                Age = appUser.Age, // Assuming Age is an int in AppUser
                RegistrationDate = appUser.LockoutEnd.HasValue ? (DateTime?)null : (DateTime?)null, // You might have a dedicated RegistrationDate field on AppUser

                RoleName = roleName,
                CityName = cityName,

                // Conditional assignments
                TaughtCourseName = taughtCourseName,
                StudentCourses = studentCourses,
                ProfilePictureUrl = appUser.ProfilePicturePath
            };

            // 6. Return the View
            return View(viewModel);
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UploadProfilePicture(string userId, IFormFile profilePicture)
        {
            // 1. Basic Validation
            if (profilePicture == null || profilePicture.Length == 0)
            {
                return Json(new { success = false, message = "Please select a valid image file." });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                var imageUrl = await pictureSettings.UpdateProfilePictureAsync(userId, profilePicture);

                // 3. Successful Response with all needed data
                return Json(new
                {
                    success = true,
                    message = "Profile picture updated successfully!", // <-- Added success message
                    imageUrl = imageUrl
                });
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateFirstName(string userId, string firstName)
        {
            // 1. Basic Validation
            if (firstName == null || firstName.Length == 0)
            {
                return Json(new { success = false, message = "please enter valid name" });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                AppUser user = await userManager.FindByIdAsync(userId);


                user.FirstName = firstName;

                var result = await userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = "Failed to update first name. Please try again." });
                }
                else
                {
                    return Json(new { success = true, message = "Success To Update First Name" });

                }
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateLastName(string userId, string lastName)
        {
            // 1. Basic Validation
            if (lastName == null || lastName.Length == 0)
            {
                return Json(new { success = false, message = "please enter valid name" });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                AppUser user = await userManager.FindByIdAsync(userId);


                user.FirstName = lastName;

                var result = await userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = "Failed to update first name. Please try again." });
                }
                else
                {
                    return Json(new { success = true, message = "Success To Update First Name" });

                }
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdatePhoneNumber(string userId, string phoneNumber)
        {
            // 1. Basic Validation
            if (phoneNumber == null || phoneNumber.Length < 11)
            {
                return Json(new { success = false, message = "please enter valid phone number" });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                AppUser user = await userManager.FindByIdAsync(userId);


                user.PhoneNumber = phoneNumber;

                var result = await userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = "Failed to update Phone number. Please try again." });
                }
                else
                {
                    return Json(new { success = true, message = "Success To Update Phone Number" });

                }
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }

        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateAge(string userId, int age)
        {
            // 1. Basic Validation
            if (age < 0)
            {
                return Json(new { success = false, message = "please enter valid phone number" });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                AppUser user = await userManager.FindByIdAsync(userId);


                user.Age = age;

                var result = await userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = "Failed to update age. Please try again." });
                }
                else
                {
                    return Json(new { success = true, message = "Success To Update age" });

                }
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }


        [Authorize]
        [HttpPost]
        public async Task<IActionResult> UpdateCity(string userId, int cityId)
        {
            // 1. Basic Validation
            if (cityId == 0)
            {
                return Json(new { success = false, message = "please choose valid city" });
            }

            try
            {
                // 2. Business Logic (Assuming this method handles the save/upload and returns the new URL)
                AppUser user = await userManager.FindByIdAsync(userId);


                user.CityId = cityId;

                var result = await userManager.UpdateAsync(user);

                if (!result.Succeeded)
                {
                    return Json(new { success = false, message = "Failed to update city. Please try again." });
                }
                else
                {
                    return Json(new { success = true, message = "Success To Update city" });

                }
            }
            catch (Exception ex)
            {
                // 4. Handle exceptions during upload/save
                // Log the exception here
                return Json(new { success = false, message = $"An error occurred during upload: {ex.Message}" });
            }
        }

        private async Task<bool> AssignClientRole(string userId, string roleId)
        {
            // 1. Find the User
            var user = await userManager.FindByIdAsync(userId);

            if (user == null)
            {
                // User not found
                return false;
            }

            // 2. (Optional but Recommended) Check if the Role exists
            var roleExists = await roleManager.FindByIdAsync(roleId);

            if (roleExists is null)
            {
                // Role does not exist
                return false;
            }

            // 3. Assign the Role
            var result = await userManager.AddToRoleAsync(user, roleExists.Name);

            // 4. Return result
            return result.Succeeded;
        }

        private void PopulateViewData()
        {
            ViewBag.allCities = new SelectList(unitOfWork.Repo<Courses.DataAccessLayer.Models.City>().GetAll(), "Id", "Name");
            ViewBag.allRoles = new SelectList(roleManager.Roles.Where(r => r.Name.ToLower() != "admin").ToList(), "Id", "Name");
            ViewBag.allCourses = new SelectList(unitOfWork.Repo<Courses.DataAccessLayer.Models.Course>().GetAll(), "Id", "Name");
        }





    }
}