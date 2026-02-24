using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Courses.BussinessLogicLayer.Repos
{
    public class QuestionRepo : IQuestionRepo
    {
        private readonly AppDbContext _appDbContext;

        public QuestionRepo(AppDbContext appDbContext)
        {
            this._appDbContext = appDbContext;
        }

        //public IEnumerable<Exam> GetExamWithQuestions(int examId)
        //    => _appDbContext.Exams.Include(exam => exam.Questions)
        //    .ThenInclude(question => question.AnswerList).Where(exam => exam.Id == examId);

        public IEnumerable<Question> GetQuestionsAndAnswersRealtedToExamByExamId(int examId)
          => _appDbContext.Questions.Include(question => question.AnswerList)
            .Where(question => question.ExamId == examId).ToList();

    }


}



