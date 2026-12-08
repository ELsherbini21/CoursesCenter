using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Repos;
using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NuGet.DependencyResolver;

namespace Dummy.PersentLayer.Controllers
{
    public class CourseController : Controller
    {
        private readonly IUnitOfWork _unitOfWork;

        public CourseController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        #region Index
        [HttpGet]
        public IActionResult Index()
        {
            var courses = _unitOfWork.Repo<Course>().GetAll()?.ToList();
            if (courses == null) return View("Error");

            var viewModels = courses.Select(course =>
            {
                var vm = new CourseViewModel(course)
                {
                    NumberOfStudents = _unitOfWork.Repo<StudentsCuorses>()
                        .GetAll().Count(sc => sc.CourseId == course.Id),
                    NumberOfTeachers = _unitOfWork.Repo<Teacher>()
                        .GetAll().Count(t => t.CourseId == course.Id)
                };
                return vm;
            }).ToList();

            return View(viewModels);
        }
        #endregion

        [Authorize]
        #region Details
        [HttpGet]
        public IActionResult Details(int id)
        {
            var course = _unitOfWork.Repo<Course>().GetById(id);
            if (course == null) return NotFound();

            var viewModel = new CourseViewModel(course)
            {
                NumberOfStudents = _unitOfWork.Repo<StudentsCuorses>()
                    .GetAll().Count(sc => sc.CourseId == course.Id),
                NumberOfTeachers = _unitOfWork.Repo<Teacher>()
                    .GetAll().Count(t => t.CourseId == course.Id)
            };

            return View(viewModel);
        }
        #endregion

        [Authorize]
        #region Create
        [HttpGet]
        public IActionResult Create() => View(new CourseViewModel());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CourseViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            try
            {
                _unitOfWork.Repo<Course>().Add(vm.CourseModelToReturn());
                _unitOfWork.Commit();
                TempData["Success"] = "Course created successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }
        #endregion

        [Authorize]
        #region Edit
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var course = _unitOfWork.Repo<Course>().GetById(id);
            if (course == null) return NotFound();
            return View(new CourseViewModel(course));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, CourseViewModel vm)
        {
            if (id != vm.Id) return BadRequest();
            if (!ModelState.IsValid) return View(vm);

            try
            {
                _unitOfWork.Repo<Course>().Update(vm.CourseModelToReturn());
                _unitOfWork.Commit();
                TempData["Success"] = "Course updated successfully!";
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return View(vm);
            }
        }
        #endregion

        [Authorize]
        #region Delete

        // Recommended Controller Structure for AJAX Delete
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            try
            {
                var course = _unitOfWork.Repo<Course>().GetById(id);

                if (course == null)
                {
                    return Json(new { success = false, message = $"Course with ID {id} not found." });
                }

                var checkIfCoursesHasTeacher = _unitOfWork.Repo<Teacher>().GetAll().Where(crs => crs.Id == course.Id).Count();

                if (checkIfCoursesHasTeacher > 0)
                    return Json(new { success = false, message = "sorry you can't delete this course , becasue it has teachers" });

                _unitOfWork.Repo<Course>().Delete(course);
                _unitOfWork.Commit();

                return Json(new { success = true, message = "Course deleted successfully." });
            }
            catch (Exception ex)
            {
                // Log the exception
                // _logger.LogError(ex, "Error deleting course {CourseId}", id);

                return Json(new { success = false, message = "An error occurred while deleting the course." });
            }
        }
        #endregion

        #region Remote Validation
        public JsonResult ValidateCourseNameIfExist(string name, int id)
        {
            var CheckCourse = _unitOfWork.Repo<Course>().GetById(id);

            if (CheckCourse != null && CheckCourse.Name.Equals(name, StringComparison.OrdinalIgnoreCase))
                return Json(true); // Name is unchanged, so it's valid.

            if (string.IsNullOrEmpty(name))
                return Json("You should enter a name for this course.");

            bool exists = _unitOfWork.Repo<Course>().GetAll()
                .Any(c => c.Name.ToLower() == name.ToLower());

            return exists
                ? Json($"Course name '{name}' already exists")
                : Json(true);
        }


        #endregion


    }
}
