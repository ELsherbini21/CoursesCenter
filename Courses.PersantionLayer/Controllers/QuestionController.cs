using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Immutable;

namespace Courses.PersantionLayer.Controllers
{
    public class QuestionController : Controller
    {
        private readonly IUnitOfWork unitOfWork;

        public QuestionController(IUnitOfWork unitOfWork)
        {
            this.unitOfWork = unitOfWork;
        }

        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(ExamQuestionViewModel examQuestionViewModel)
        {
            if (!ModelState.IsValid)
                return BadRequest();

            // Create base question object
            Question question = new Question();

            if (examQuestionViewModel.AnswersList?.Count > 2)
                question.Type = "MCQ";
            else
            {
                question.Type = "TF";

                question.AnswerList.Add(new Answer { Text = "True" });
                question.AnswerList.Add(new Answer { Text = "False" });
            }


            // Common properties
            question.ExamId = examQuestionViewModel.ExamId;
            question.Body = examQuestionViewModel.Body;
            question.Mark = examQuestionViewModel.Mark;
            question.RightAnswer = examQuestionViewModel.RightAnswer;

            // Add answers
            if (question.Type.ToLower().Contains("mcq"))
                foreach (var item in examQuestionViewModel.AnswersList ?? Enumerable.Empty<string>())
                {
                    question.AnswerList.Add(new Answer { Text = item });
                }

            // Save to DB
            unitOfWork.Repo<Question>().Add(question);
            unitOfWork.Commit();

            return RedirectToAction("ShowExamQuestionOptions", "Exam",
                new { id = examQuestionViewModel.ExamId });
        }


        [HttpPost]
        public IActionResult ConfirmDelete(int id)
        {
            var question = unitOfWork.Repo<Question>().GetById(id);

            if (question == null)
                return NotFound();

            unitOfWork.Repo<Question>().Delete(question);

            unitOfWork.Commit();

            return Ok();
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var qustion = unitOfWork.Repo<Question>().GetById(id);

            if (qustion == null)
                return NotFound();

            var examQuestionViewModel = new ExamQuestionViewModel()
            {
                questionId = qustion.Id,
                ExamId = qustion.ExamId,
                Body = qustion.Body,
                Mark = qustion.Mark,
                AnswersList = qustion.AnswerList.Select(s => s.Text).ToList(),
                RightAnswer = qustion.RightAnswer,
                ExamName = qustion.Exam.Title
            };

            if (qustion.AnswerList.Count() == 2)
                return View("_EditQuestionTFPartial", examQuestionViewModel);

            else
                return View("_EditQuestionMCQPartial", examQuestionViewModel);


        }

        [HttpPost]
        public IActionResult EditTrueFalse(ExamQuestionViewModel entityViewModel)
        {
            if (ModelState.IsValid)
            {
                var entityModel = unitOfWork.Repo<Question>().GetById(entityViewModel.questionId.Value);

                if (entityModel is not null)
                {
                    entityModel.Body = entityViewModel.Body;

                    entityModel.Mark = entityViewModel.Mark;

                    entityModel.RightAnswer = entityViewModel.RightAnswer;

                    unitOfWork.Repo<Question>().Update(entityModel);

                    unitOfWork.Commit();

                    return RedirectToAction("ShowExamQuestionOptions", "Exam", new { id = entityViewModel.ExamId });
                }
            }
            return NotFound();
            // answer list will be true of false .only .

        }


        [HttpPost]
        public IActionResult EditMcq(ExamQuestionViewModel entityViewModel)
        {
            if (ModelState.IsValid)
            {
                var entityModel = unitOfWork.Repo<Question>().GetById(entityViewModel.questionId.Value);

                if (entityModel is not null)
                {
                    entityModel.Body = entityViewModel.Body;

                    entityModel.Mark = entityViewModel.Mark;

                    entityModel.RightAnswer = entityViewModel.RightAnswer;

                    var listOfAnswerRealtedToThisQuestion = unitOfWork.Repo<Answer>().GetAll().Where(an => an.QuestionId == entityViewModel.questionId.Value);

                    var listofAnswerList = new List<Answer>();

                    foreach (var answer in entityModel.AnswerList)
                    {
                        unitOfWork.Repo<Answer>().Delete(answer);
                    }

                    foreach (var item in entityViewModel.AnswersList)
                    {

                        listofAnswerList.Add(new Answer() { QuestionId = entityViewModel.questionId.Value, Text = item });
                    }

                    entityModel.AnswerList = listofAnswerList;

                    unitOfWork.Repo<Question>().Update(entityModel);

                    unitOfWork.Commit();

                    return RedirectToAction("ShowExamQuestionOptions", "Exam", new { id = entityViewModel.ExamId });
                }
            }
            return NotFound();
            // answer list will be true of false .only .

        }

    }
}
