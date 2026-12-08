using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Courses.PersantionLayer.Helper;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using SixLabors.ImageSharp;
using System.Threading.Tasks;

namespace Dummy.PersentLayer.Controllers
{
    public class TeacherController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IGroupRepo groupOfCoursesRepo;
        private readonly UserManager<AppUser> userManager;

        public TeacherController(IUnitOfWork _unitOfWork, IGroupRepo groupOfCoursesRepo, UserManager<AppUser> userManager)
        {
            this.unitOfWork = _unitOfWork;
            this.groupOfCoursesRepo = groupOfCoursesRepo;
            this.userManager = userManager;
        }

        #region Index
        public async Task<IActionResult> Index()
        {

            // query to get all users that registered at teachers . 
            var allUserThatRolesIsTeacher = await userManager.GetUsersInRoleAsync("Teacher");

            var queryToGetAllTeachers = from user in allUserThatRolesIsTeacher
                                        join teacher in unitOfWork.Repo<Teacher>().GetAll() on user.Id equals teacher.AppUserId
                                        select new TeacherViewModel
                                        {
                                            Id = teacher.Id,
                                            Name = $"{user.FirstName} {user.LastName}",
                                            Age = user.Age,
                                            PhoneNumber = user.PhoneNumber,
                                            Email = user.Email,
                                            CourseId = teacher.CourseId,
                                            Course = teacher.Course.Name,
                                            CityId = user.CityId,
                                            City = user.City.Name,
                                            ProfilePictureUrl = user.ProfilePicturePath,
                                            AppUserId = user.Id
                                        };

            return View(queryToGetAllTeachers);
        }

        #endregion

        //#region Delete
        //[HttpPost]
        //public async Task<IActionResult> ConfirmDelete(int id)
        //{
        //    var teacherToDelete = unitOfWork.Repo<Teacher>().GetById(id);

        //    if (teacherToDelete == null)
        //        return Json(new { success = false, message = "Teacher not found." });

        //    var appUserId = teacherToDelete.AppUserId;

        //    var gettingUser = await userManager.FindByIdAsync(appUserId);

        //    unitOfWork.Repo<Teacher>().Delete(teacherToDelete);

        //    unitOfWork.Commit();

        //    await userManager.DeleteAsync(gettingUser);

        //    return Json(new { success = true, message = "Teacher deleted successfully." });
        //}
        //#endregion

        [HttpPost]
        // Add these methods to your TeacherController
        public async Task<IActionResult> AssignCourseToTeacher(string userId, int courseId)
        {
            // Add user to Teacher table with selected course
            // Return JSON: { success: true, message: "..." }

            if (userId == null || courseId == 0)
                return Json(new { success = false, message = "sorry you can't add this teacher to this course " });

            var teacherToAdd = new Teacher() { AppUserId = userId, CourseId = courseId };

            unitOfWork.Repo<Teacher>().Add(teacherToAdd);

            unitOfWork.Commit();

            return Json(new { success = true, message = "Teacher added successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> RemoveTeacherFromCourse(int teacherId, string userId)
        {
            // If you want to implement this action, add it here
            // Otherwise, the JavaScript will fall back to DeleteTeacher

            var teacher = unitOfWork.Repo<Teacher>().GetAll()
                .FirstOrDefault(t => t.Id == teacherId && t.AppUserId == userId);

            if (teacher == null)
                return Json(new { success = false, message = "Teacher not found." });

            unitOfWork.Repo<Teacher>().Delete(teacher);


            unitOfWork.Commit();

            return Json(new { success = true, message = "Teacher removed from course successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteTeacher(int id)
        {
            // Delete from Teacher table only
            // Return JSON: { success: true, message: "..." }
            var teacher = unitOfWork.Repo<Teacher>().GetById(id);

            if (teacher == null)
                return Json(new { success = false, message = "sorry you can't delete this teacher " });

            var teacherGroup = unitOfWork.Repo<Group>().GetAll().First(g => g.TeacherId == id);

            var usersInThisGroup = unitOfWork.Repo<UserInGroup>().GetAll().Where(g => g.GroupId == teacherGroup.Id);

            foreach (var item in usersInThisGroup)

                unitOfWork.Repo<UserInGroup>().Delete(item);

            var groupOfThisTeacher = unitOfWork.Repo<Group>().GetAll().Where(g => g.TeacherId == id);

            if (groupOfThisTeacher is not null)
            {
                foreach (var item in groupOfThisTeacher)
                    unitOfWork.Repo<Group>().Delete(item);
            }

            var checkIfUserHasStudents = unitOfWork.Repo<StudentsTeachers>().GetAll().Where(st => st.TeacherId == teacher.Id).Count();

            if (checkIfUserHasStudents > 0)
                return Json(new { success = false, message = "sorry you can't delete this teacher , becasue it has student " });

                unitOfWork.Repo<Teacher>().Delete(teacher);

            unitOfWork.Commit();

            return Json(new { success = true, message = "Teacher deleted successfully." });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCourse(int teacherId, int courseId)
        {
            var teacher = unitOfWork.Repo<Teacher>().GetById(teacherId);

            if (teacher == null)
                return Json(new { success = false, message = "sorry you can't change the course for this teacher " });

            teacher.CourseId = courseId;

            unitOfWork.Repo<Teacher>().Update(teacher);

            unitOfWork.Commit();

            return Json(new { success = true, message = "Course of this teacher changed successfully." });

        }

    }
}
