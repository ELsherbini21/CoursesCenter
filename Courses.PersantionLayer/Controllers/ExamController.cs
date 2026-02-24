using AspNetCoreGeneratedDocument;
using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Repos;
using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Courses.PersantionLayer.Controllers
{
    public class ExamController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly IQuestionRepo questionRepo;
        private readonly UserManager<AppUser> userManager;

        public ExamController(IUnitOfWork unitOfWork, IQuestionRepo questionRepo, UserManager<AppUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.questionRepo = questionRepo;
            this.userManager = userManager;
        }

        public IActionResult Index()
        {
            List<Exam> listOfExams = new List<Exam>();

            listOfExams = unitOfWork.Repo<Exam>().GetAll().ToList();

            var ListOfPracticalExamsViewModel = new List<ExamViewModel>();

            foreach (var item in listOfExams)
            {
                var examViewModel = new ExamViewModel()
                {
                    Id = item.Id,
                    Title = item.Title,
                    Time = item.Time,
                    Course = item.Course,
                    CourseId = item.CourseId
                };


                ListOfPracticalExamsViewModel.Add(examViewModel);
            }

            return View(ListOfPracticalExamsViewModel);
        }

        [HttpGet]
        public IActionResult Create(int courseid, int teacherId)
        {

            var examViewModel = new ExamViewModel();

            examViewModel.Course = unitOfWork.Repo<Course>().GetById(courseid);

            examViewModel.teacherId = teacherId;

            return View(examViewModel);
        }

        [HttpPost]
        public IActionResult Create(ExamViewModel examViewModel)
        {
            if (ModelState.IsValid)
            {
                var practicalExam = examViewModel.GetExamFromExamViewModel();

                unitOfWork.Repo<Exam>().Add(practicalExam);

                unitOfWork.Commit();

                return RedirectToAction("Index");
            }
            return View(examViewModel);
        }

        // Best solution: Use projection to avoid proxy objects entirely
        [HttpGet]
        public IActionResult ShowExamQuestionOptions(int id)
        {
            var exam = unitOfWork.Repo<Exam>().GetById(id);

            var examQuestionViewModel = new ExamQuestionViewModel()
            {
                ExamId = id,
                ExamName = exam.Title
            };


            var allQuestions = questionRepo.GetQuestionsAndAnswersRealtedToExamByExamId(id);

            ViewBag.Questions = allQuestions;

            return View(examQuestionViewModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ConfirmDelete(int id)
        {
            var exam = unitOfWork.Repo<Exam>().GetById(id);

            if (exam == null)
            {
                return Json(new { success = false, message = "Exam not found." });
            }

            unitOfWork.Repo<Exam>().Delete(exam);
            unitOfWork.Commit();

            return Json(new { success = true, message = "Exam deleted successfully." });
        }

        [HttpGet]
        public IActionResult StudentExams(int studentId)
        {
            // get list of list of teachers of this Studetnt 
            var allStudentRecordInStudentTeacherTable = unitOfWork.Repo<StudentsTeachers>().GetAll().Where(s => s.StudentId == studentId).ToList();


            var listOfExamRealtedToStudent = from exam in unitOfWork.Repo<Exam>().GetAll()
                                             join teacher in allStudentRecordInStudentTeacherTable on exam.TeacherId equals teacher.TeacherId
                                             select new ExamViewModel()
                                             {
                                                 Id = exam.Id,
                                                 Title = exam.Title,
                                                 Time = exam.Time,
                                                 Course = exam.Course,
                                                 CourseId = exam.CourseId,
                                                 IsExamCompleted = exam.IsExamCompleted
                                             };


            listOfExamRealtedToStudent = listOfExamRealtedToStudent.Where(exam => exam.IsExamCompleted == true);

            return View(listOfExamRealtedToStudent);
        }

        [HttpPost]
        public async Task<IActionResult> ToggleExamStatus(int examId, bool isCompleted)
        {
            try
            {
                var exam = unitOfWork.Repo<Exam>().GetById(examId);

                if (exam == null)
                {
                    return Json(new { success = false, message = "Exam not found" });
                }

                // Get current user
                var currentUser = await userManager.GetUserAsync(User);

                var userRoles = await userManager.GetRolesAsync(currentUser);
                var isAdmin = userRoles.Any(r => r.ToLower() == "admin");
                var isTeacher = userRoles.Any(r => r.ToLower() == "teacher");

                // Check authorization
                if (!isAdmin)
                {
                    if (isTeacher)
                    {
                        var teacher = unitOfWork.Repo<Teacher>()
                            .GetAll()
                            .FirstOrDefault(t => t.AppUserId == currentUser.Id);

                        if (teacher == null || exam.TeacherId != teacher.Id)
                        {
                            return Json(new { success = false, message = "Unauthorized to update this exam" });
                        }
                    }
                    else
                    {
                        return Json(new { success = false, message = "Unauthorized" });
                    }
                }

                exam.IsExamCompleted = isCompleted;

                unitOfWork.Repo<Exam>().Update(exam);

                unitOfWork.Commit();

                return Json(new { success = true, message = "Exam status updated successfully" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

    }
}
