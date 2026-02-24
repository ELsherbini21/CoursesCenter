using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer;
using Courses.DataAccessLayer.Models;
using Microsoft.EntityFrameworkCore;

namespace Courses.BussinessLogicLayer.Repos
{
    public class ExamRepo : GenericRepo<Exam>, IExamRepo
    {
        public ExamRepo(AppDbContext appDbContext) : base(appDbContext)
        {
        }

        public IEnumerable<Exam> GetExamWithQuestions(int examId)
            => _appDbContext.Exams.Include(exam => exam.Questions).ThenInclude(question => question.AnswerList).Where(exam => exam.Id == examId);



    }

}




