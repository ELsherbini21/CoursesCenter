using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Courses.PersantionLayer.Helper;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using Microsoft.EntityFrameworkCore.Storage.Json;
using NuGet.Repositories;
using System.Collections.Immutable;
using System.Text.Json.Serialization;

namespace Dummy.PersentLayer.Controllers
{
    public class StudentController : Controller
    {
        private readonly IUnitOfWork unitOfWork;
        private readonly UserManager<AppUser> userManager;

        public StudentController(IUnitOfWork unitOfWork, UserManager<AppUser> userManager)
        {
            this.unitOfWork = unitOfWork;
            this.userManager = userManager;
        }

        #region Index

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            // query to get all users that registered at teachers . 
            var allUserThatRolesIsStudent = await userManager.GetUsersInRoleAsync(ApplicationDbContextSeed.GetStudentName);

            var queryToGetAllStudent = from user in allUserThatRolesIsStudent
                                       join stud in unitOfWork.Repo<Student>().GetAll() on user.Id equals stud.AppUserId
                                       select new StudentViewModel
                                       {
                                           Id = stud.Id,
                                           Name = $"{user.FirstName} {user.LastName}",
                                           PhoneNumber = user.PhoneNumber,
                                           Email = user.Email,
                                           AppUserId = stud.AppUserId
                                       };

            return View(queryToGetAllStudent);
        }
        #endregion

        #region Edit

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var student = unitOfWork.Repo<Student>().GetById(id);

            if (student == null)
                return NotFound();

            var studentCourses = unitOfWork.Repo<StudentsCuorses>()
                .GetAll()
                .Where(sc => sc.StudentId == id)
                .ToList();

            var studentName = await userManager.FindByIdAsync(student.AppUserId).ContinueWith(task => $"{task.Result.FirstName} {task.Result.LastName}");

            var viewModel = new StudentsCoursePaymentViewModel
            {
                Id = student.Id,

                Name = studentName,

                StudentCoursesViewModel = studentCourses
                    .Select((sc, index) => new StudentsCoursesViewModel
                    {
                        Id = sc.Id,
                        StudentId = sc.StudentId,
                        CourseId = sc.CourseId,
                        IsStudentCompletePaid = sc.IsStudentCompletePaid,

                    }).ToList()
            };

            viewModel.Name = await userManager.FindByIdAsync(student.AppUserId).ContinueWith(task => $"{task.Result.FirstName} {task.Result.LastName}");


            return View(viewModel);
        }


        [HttpPost]
        public IActionResult Edit(StudentsCoursePaymentViewModel studentViewModel)
        {

            if (!ModelState.IsValid)
                return View(studentViewModel);

            foreach (var courseVM in studentViewModel.StudentCoursesViewModel)
            {
                var studentCourse = unitOfWork.Repo<StudentsCuorses>()
                    .GetAll()
                    .FirstOrDefault(sc => sc.StudentId == courseVM.StudentId && sc.CourseId == courseVM.CourseId);

                if (studentCourse != null)
                {
                    if (courseVM.IsStudentCompletePaid == true && studentCourse.IsStudentCompletePaid == false)
                        studentCourse.IsStudentCompletePaid = true;
                    else if (courseVM.IsStudentCompletePaid == false && studentCourse.IsStudentCompletePaid == true)
                        studentCourse.IsStudentCompletePaid = false;

                    unitOfWork.Repo<StudentsCuorses>().Update(studentCourse);
                }
                unitOfWork.Commit();

            }

            unitOfWork.Commit();

            return RedirectToAction("Index");
        }

        #endregion 

        #region Delete

        [HttpPost]
        public async Task<IActionResult> ConfirmDelete(int id)
        {
            var studentToDelete = unitOfWork.Repo<Student>().GetById(id);

            if (studentToDelete == null)

                return Json(new { success = false, message = "Student not found." });

            var appUserId = studentToDelete.AppUserId;

            var gettingUser = await userManager.FindByIdAsync(appUserId);

            unitOfWork.Repo<Student>().Delete(studentToDelete);

            unitOfWork.Commit();

            return Json(new { success = true, message = $"{gettingUser.FirstName} {gettingUser.LastName} deleted successfully." });
        }
        #endregion

        #region Details

        [HttpGet]
        public async Task<IActionResult> Details(int id)
        {
            var student = unitOfWork.Repo<Student>().GetById(id);

            var user = await userManager.FindByIdAsync(student.AppUserId);

            if (student == null)
                return NotFound();

            var studentViewModel = new StudentViewModel()
            {
                Id = student.Id,
                Age = user.Age,
                Name = $"{user.FirstName} {user.LastName}",
                PhoneNumber = user.PhoneNumber,
                Email = user.Email,
                City = user.City.Name

            };



            var studentCoursesModel = unitOfWork.Repo<StudentsCuorses>().GetAll().Where(sc => sc.StudentId == id).ToList();

            // Here i make assing to list of view model 
            studentViewModel.AssignStudentCoursesToStudentCoursesViewModel(studentCoursesModel);

            return View(studentViewModel);
        }
        #endregion

        [Route("Student/GetAllTeachersRealtedToCourse")]
        [HttpGet]
        public IActionResult GetAllTeachersRealtedToCourse(int courseId)
        {
            var teachersRealtedToCourse = unitOfWork
                .Repo<Teacher>()
                .GetAll()
                .Where(entity => entity.CourseId == courseId)
                .Select(t => new { id = t.Id, name = userManager.FindByIdAsync(t.AppUserId).Result.FirstName + " " + userManager.FindByIdAsync(t.AppUserId).Result.LastName })
                .ToList();

            return Json(teachersRealtedToCourse);
        }

        [HttpGet]
        public async Task<IActionResult> AddCourse(int id)
        {
            var student = unitOfWork.Repo<Student>().GetById(id);

            if (student == null)
                return NotFound();

            var user = await userManager.FindByIdAsync(student.AppUserId);

            if (user == null)
                return NotFound();

            var studentViewModel = new StudentViewModel()
            {
                Id = student.Id,
                Name = $"{user.FirstName} {user.LastName}",
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Age = user.Age,
                City = user.City.Name,


            };

            // get all Course 
            var allCourses = from teacher in unitOfWork.Repo<Teacher>().GetAll()
                             join course in unitOfWork.Repo<Course>().GetAll() on teacher.CourseId equals course.Id
                             select course;

            // Here i get all courses of Student .
            var allCoursesRelatedToStudent = unitOfWork.Repo<StudentsCuorses>()
                .GetAll()
                .Where(entity => entity.StudentId == id)
                .Select(studCourse => studCourse.Course.Name.ToLower())
                .ToList();

            ViewBag.listOfCourses = allCourses
                .ExceptBy(allCoursesRelatedToStudent, course => course.Name.ToLower())
                .ToList();

            return View(studentViewModel);
        }

        [HttpPost]
        public IActionResult AddCourse(int Id, int courseId, bool IsStudentCompletePaid, int TeacherId)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var studentCourse = new StudentsCuorses() { StudentId = Id, CourseId = courseId, IsStudentCompletePaid = IsStudentCompletePaid };

            var studentTeacher = new StudentsTeachers() { StudentId = Id, TeacherId = TeacherId };

            unitOfWork.Repo<StudentsCuorses>().Add(studentCourse);

            unitOfWork.Repo<StudentsTeachers>().Add(studentTeacher);

            var gettingGroup = unitOfWork.Repo<Group>().GetAll().FirstOrDefault(group => group.TeacherId == TeacherId);

            var gettingUserIdOfStudent = unitOfWork.Repo<Student>().GetById(Id).AppUserId;

            if (gettingGroup != null)
                unitOfWork.Repo<UserInGroup>().Add(new UserInGroup() { GroupId = gettingGroup.Id, AppUserId = gettingUserIdOfStudent });

            unitOfWork.Commit();

            return RedirectToAction("Details", new
            {
                id = Id
            });
        }

        [HttpGet]
        public IActionResult GenerateEmailSuggestions(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest("Name is required.");

            // Domain list: you can include "prettier" or non-mainstream ones
            var domains = new[] {
                "gmail.com",
                "outlook.com",
                "devmail.com",
                "protonmail.com",
                "mail.com",
                "inbox.com",
                "techmail.dev"
            };

            var suffixes = new[] {
                "",
                "dev",
                "app",
                "studio",
                "hq",
                "works",
                "pro"
            };

            var random = new Random();
            var parts = name.Trim().ToLower()
                .Split(' ', StringSplitOptions.RemoveEmptyEntries);
            var suggestions = new List<string>();

            if (parts.Length == 0)
                return Ok(suggestions);

            string first = parts[0];
            string last = parts.Length > 1 ? parts[1] : "";

            foreach (var domain in domains)
            {
                // Variant 1: firstname@domain
                suggestions.Add($"{first}@{domain}");

                // Variant 2: firstname.lastname@domain
                if (!string.IsNullOrEmpty(last))
                    suggestions.Add($"{first}.{last}@{domain}");

                // Variant 3: firstname + suffix
                var suffix = suffixes[random.Next(suffixes.Length)];
                if (!string.IsNullOrEmpty(suffix))
                    suggestions.Add($"{first}{suffix}@{domain}");

                // Variant 4: initials
                if (!string.IsNullOrEmpty(last))
                    suggestions.Add($"{first[0]}{last}@{domain}");

                // Variant 5: last + first
                if (!string.IsNullOrEmpty(last))
                    suggestions.Add($"{last}.{first}@{domain}");
            }

            // Remove duplicates and limit to, say, 10
            var result = suggestions
                .Distinct()
                .Take(10)
                .ToList();

            return Ok(result);
        }


        // In your StudentController (or wherever this action resides)

        // Change the return type and method verb/name for clarity, and consider adding [ValidateAntiForgeryToken]
        [HttpDelete]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteStudentCourse(int id)
        {
            // 1. Retrieve the StudentCourse entry
            var courseEntry = unitOfWork.Repo<StudentsCuorses>().GetById(id);

            if (courseEntry == null)
            {
                return NotFound();
            }

            try
            {
                // -----------------------------------------------------------
                // Step A: Delete the Student-Course Link
                // -----------------------------------------------------------
                unitOfWork.Repo<StudentsCuorses>().Delete(courseEntry);


                // -----------------------------------------------------------
                // Step B: Find and Delete the Student-Teacher Link
                // -----------------------------------------------------------

                // 1. Find the Teacher ID for this specific Course
                // (Assuming a course usually has one main teacher, but we handle list just in case)
                var teacherId = unitOfWork.Repo<Teacher>()
                                          .GetAll()
                                          .Where(t => t.CourseId == courseEntry.CourseId)
                                          .Select(t => t.Id)
                                          .FirstOrDefault();

                if (teacherId != 0) // Ensure a teacher was found
                {
                    // 2. Find the specific Student-Teacher relationship entity
                    // We search for the row that matches both the Student AND the Teacher
                    var studentTeacherEntry = unitOfWork.Repo<StudentsTeachers>()
                                                        .GetAll()
                                                        .FirstOrDefault(st => st.StudentId == courseEntry.StudentId
                                                                           && st.TeacherId == teacherId);

                    // 3. Delete it if it exists
                    if (studentTeacherEntry != null)
                    {
                        unitOfWork.Repo<StudentsTeachers>().Delete(studentTeacherEntry);
                    }
                }


                // -----------------------------------------------------------
                // Step C: Delete the User from Group (SignalR/Chat Group?)
                // -----------------------------------------------------------

                // 1. Get the Student entity to find their AppUserId
                var studentEntity = unitOfWork.Repo<Student>().GetById(courseEntry.StudentId);

                if (studentEntity != null)
                {
                    // 2. Find the UserInGroup entry
                    // Changed .First() to .FirstOrDefault() to prevent crash if group entry is missing
                    var userInGroupToDelete = unitOfWork.Repo<UserInGroup>()
                                                        .GetAll()
                                                        .FirstOrDefault(s => s.AppUserId == studentEntity.AppUserId);

                    if (userInGroupToDelete != null)
                    {
                        unitOfWork.Repo<UserInGroup>().Delete(userInGroupToDelete);
                    }
                }

                // -----------------------------------------------------------
                // Step D: Commit Transaction
                // -----------------------------------------------------------
                unitOfWork.Commit();

                return NoContent();
            }
            catch (Exception ex)
            {
                // Ideally: _logger.LogError(ex, "Error deleting student course {Id}", id);
                return StatusCode(500, new { success = false, message = "An error occurred during deletion." });
            }
        }


        [HttpPost]
        public async Task<IActionResult> AddUserAsStudent(string userId)
        {
            try
            {
                var user = await userManager.FindByIdAsync(userId);

                if (user == null)
                {
                    return Json(new { success = false, message = "User not found." });
                }

                // Check if student already exists
                var existingStudent = unitOfWork.Repo<Student>().GetAll().FirstOrDefault(s => s.AppUserId == userId);

                if (existingStudent != null)
                {
                    return Json(new { success = false, message = "User is already a student." });
                }

                // Create new student record
                var student = new Student
                {
                    AppUserId = userId
                };

                unitOfWork.Repo<Student>().Add(student);

                unitOfWork.Commit();

                return Json(new { success = true, message = "Student enrolled successfully." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = $"Error: {ex.Message}" });
            }
        }

        [HttpGet]
        public async Task<IActionResult> StartExam(int id)  //id => id of exam 
        {
            try
            {
                // Get the Exam
                var exam = unitOfWork.Repo<Exam>()
                    .GetAll()
                    .FirstOrDefault(e => e.Id == id);

                if (exam == null)
                    return NotFound("Exam not found");

                // Load questions with answers
                var allQuestions = unitOfWork.Repo<Question>()
                    .GetAll()
                    .Where(q => q.ExamId == id)
                    .ToList();

                // Load answers for each question
                foreach (var question in allQuestions)
                {
                    question.AnswerList = unitOfWork.Repo<Answer>()
                        .GetAll()
                        .Where(a => a.QuestionId == question.Id)
                        .ToList();
                }

                // Create ViewModel
                var viewModel = new ExamStartViewModel
                {
                    ExamId = exam.Id,
                    ExamTitle = exam.Title,
                    DurationMinutes = exam.Time,
                    Questions = allQuestions.Select(q => new QuestionClientViewModel
                    {
                        QuestionId = q.Id,  // THIS IS THE FIX - was Id before
                        Body = q.Body,
                        Mark = int.Parse(q.Mark),
                        Type = q.Type,
                        AnswerList = q.AnswerList.Select(a => new AnswerClientViewModel
                        {
                            Id = a.Id,
                            Text = a.Text
                        }).ToList()
                    }).ToList()
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in StartExam: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading exam";
                return RedirectToAction("Index", "Home");
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SubmitExam(StudentExamSubmissionViewModel submissionData)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Invalid submission data.";
                    return RedirectToAction("Index", "Home");
                }

                // Get current user
                var currentUser = await userManager.GetUserAsync(User);
                if (currentUser == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Find student
                var student = unitOfWork.Repo<Student>()
                    .GetAll()
                    .FirstOrDefault(s => s.AppUserId == currentUser.Id);

                if (student == null)
                {
                    TempData["ErrorMessage"] = "Student not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Get exam
                var exam = unitOfWork.Repo<Exam>()
                    .GetAll()
                    .FirstOrDefault(e => e.Id == submissionData.ExamId);

                if (exam == null)
                {
                    TempData["ErrorMessage"] = "Exam not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Check if already submitted
                var existingSubmission = unitOfWork.Repo<StudentExam>()
                    .GetAll()
                    .FirstOrDefault(se => se.ExamId == submissionData.ExamId && se.StudentId == student.Id);

                if (existingSubmission != null)
                {
                    TempData["ErrorMessage"] = "You have already submitted this exam.";
                    return RedirectToAction("ExamResults", new { studentExamId = existingSubmission.Id });
                }

                // Load questions with answers
                var examQuestions = unitOfWork.Repo<Question>()
                    .GetAll()
                    .Where(q => q.ExamId == exam.Id)
                    .ToList();

                foreach (var question in examQuestions)
                {
                    question.AnswerList = unitOfWork.Repo<Answer>()
                        .GetAll()
                        .Where(a => a.QuestionId == question.Id)
                        .ToList();
                }

                // Calculate total marks
                decimal examTotalMarks = examQuestions.Sum(q => decimal.Parse(q.Mark));

                // Create StudentExam entry
                var studentExam = new StudentExam
                {
                    ExamId = submissionData.ExamId,
                    StudentId = student.Id,
                    StartTime = DateTime.Now.AddSeconds(-submissionData.TimeSpent),
                    SubmitTime = DateTime.Now,
                    TotalQuestions = submissionData.TotalQuestions,
                    CorrectAnswers = 0,
                    WrongAnswers = 0,
                    SkippedQuestions = submissionData.TotalQuestions - submissionData.AnsweredQuestions,
                    Score = 0,
                    Percentage = 0,
                    Grade = "Pending",
                    IsPassed = false,
                    Status = "Submitted",
                    TimeTakenSeconds = submissionData.TimeSpent,
                    IpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "",
                    BrowserInfo = Request.Headers["User-Agent"].ToString()
                };

                unitOfWork.Repo<StudentExam>().Add(studentExam);
                unitOfWork.Commit();

                // Process answers
                var studentAnswerEntries = new List<StudentAnswer>();
                int correctCount = 0;
                decimal totalScore = 0;
                var studentAnswers = submissionData.GetStudentAnswers();

                foreach (var answer in studentAnswers)
                {
                    var question = examQuestions.FirstOrDefault(q => q.Id == answer.Key);
                    if (question == null) continue;

                    var selectedAnswer = question.AnswerList.FirstOrDefault(a => a.Id == answer.Value);
                    bool isCorrect = false;

                    if (selectedAnswer != null && !string.IsNullOrEmpty(question.RightAnswer))
                    {
                        isCorrect = selectedAnswer.Text.Equals(question.RightAnswer, StringComparison.OrdinalIgnoreCase);
                    }

                    var studentAnswer = new StudentAnswer
                    {
                        StudentExamId = studentExam.Id,
                        QuestionId = answer.Key,
                        SelectedAnswerId = answer.Value,
                        SelectedAnswerText = selectedAnswer?.Text ?? "",
                        IsCorrect = isCorrect,
                        MarkObtained = isCorrect ? decimal.Parse(question.Mark) : 0,
                        TimeSpentOnQuestion = 0
                    };

                    studentAnswerEntries.Add(studentAnswer);

                    if (isCorrect)
                    {
                        correctCount++;
                        totalScore += decimal.Parse(question.Mark);
                    }
                }

                foreach (var item in studentAnswerEntries)
                {
                    unitOfWork.Repo<StudentAnswer>().Add(item);
                }

                // Update StudentExam with results
                studentExam.CorrectAnswers = correctCount;
                studentExam.WrongAnswers = submissionData.AnsweredQuestions - correctCount;
                studentExam.Score = totalScore;
                studentExam.Percentage = examTotalMarks > 0 ? (totalScore / examTotalMarks) * 100 : 0;
                studentExam.Grade = CalculateGrade(studentExam.Percentage);
                studentExam.IsPassed = studentExam.Percentage >= 60;

                unitOfWork.Repo<StudentExam>().Update(studentExam);
                unitOfWork.Commit();

                TempData["SubmissionSuccess"] = true;
                return RedirectToAction("ExamResults", new { studentExamId = studentExam.Id });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in SubmitExam: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                TempData["ErrorMessage"] = "An error occurred while submitting the exam.";
                return RedirectToAction("Index", "Home");
            }
        }

        [HttpGet]
        public IActionResult TestExamAccess(int id)
        {
            var exam = unitOfWork.Repo<Exam>().GetById(id);
            if (exam == null)
            {
                return Content($"Exam with ID {id} not found");
            }
            return Content($"Exam found: {exam.Id} - {exam.Title}");
        }

        // In your StudentController, add this to ExamResults action
        [HttpGet]
        public async Task<IActionResult> ExamResults(int id)  // id => studentExamId
        {
            try
            {
                // Get StudentExam
                var studentExam = unitOfWork.Repo<StudentExam>()
                    .GetAll()
                    .FirstOrDefault(se => se.Id == id);

                if (studentExam == null)
                {
                    TempData["ErrorMessage"] = "Exam results not found.";
                    return RedirectToAction("Index", "Home");
                }

                // Get Exam
                var exam = unitOfWork.Repo<Exam>().GetById(studentExam.ExamId);

                // Get Student
                var student = unitOfWork.Repo<Student>().GetById(studentExam.StudentId);
                var user = await userManager.FindByIdAsync(student.AppUserId);

                // Get Course
                var course = unitOfWork.Repo<Course>().GetById(exam.CourseId);

                // Get all questions for this exam
                var questions = unitOfWork.Repo<Question>()
                    .GetAll()
                    .Where(q => q.ExamId == exam.Id)
                    .ToList();

                // Get student answers
                var studentAnswers = unitOfWork.Repo<StudentAnswer>()
                    .GetAll()
                    .Where(sa => sa.StudentExamId == id)
                    .ToList();

                // Build question results
                var questionResults = new List<QuestionResultViewModel>();

                foreach (var question in questions)
                {
                    // Get all answers for this question
                    var allAnswers = unitOfWork.Repo<Answer>()
                        .GetAll()
                        .Where(a => a.QuestionId == question.Id)
                        .ToList();

                    // Get student's answer for this question
                    var studentAnswer = studentAnswers.FirstOrDefault(sa => sa.QuestionId == question.Id);

                    var questionResult = new QuestionResultViewModel
                    {
                        QuestionId = question.Id,
                        Body = question.Body,
                        Mark = int.Parse(question.Mark),
                        MarkObtained = studentAnswer?.MarkObtained ?? 0,
                        IsCorrect = studentAnswer?.IsCorrect ?? false,
                        StudentAnswer = studentAnswer?.SelectedAnswerText ?? "",
                        CorrectAnswer = question.RightAnswer,
                        Options = allAnswers.Select(a => new AnswerOptionViewModel
                        {
                            Id = a.Id,
                            Text = a.Text,
                            IsCorrect = a.Text.Equals(question.RightAnswer, StringComparison.OrdinalIgnoreCase)
                        }).ToList()
                    };

                    questionResults.Add(questionResult);
                }

                // Create ViewModel
                var viewModel = new ExamResultsViewModel
                {
                    StudentExamId = studentExam.Id,
                    ExamId = exam.Id,

                    ExamTitle = exam.Title,
                    CourseName = course?.Name ?? "N/A",
                    StudentName = $"{user.FirstName} {user.LastName}",
                    StudentId = student.Id.ToString(),
                    ExamDate = studentExam.SubmitTime,
                    Score = studentExam.Score,
                    TotalMarks = questions.Sum(q => decimal.Parse(q.Mark)),
                    Percentage = studentExam.Percentage,
                    Grade = studentExam.Grade,
                    IsPassed = studentExam.IsPassed,
                    CorrectAnswers = studentExam.CorrectAnswers,
                    WrongAnswers = studentExam.WrongAnswers,
                    SkippedQuestions = studentExam.SkippedQuestions,
                    TimeTaken = studentExam.TimeTakenSeconds,
                    Questions = questionResults
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error in ExamResults: {ex.Message}");
                TempData["ErrorMessage"] = "Error loading exam results.";
                return RedirectToAction("Index", "Home");
            }
        }

        private string CalculateGrade(decimal percentage)
        {
            if (percentage >= 90) return "A+";
            if (percentage >= 80) return "A";
            if (percentage >= 70) return "B";
            if (percentage >= 60) return "C";
            if (percentage >= 50) return "D";
            return "F";
        }


    }
}
