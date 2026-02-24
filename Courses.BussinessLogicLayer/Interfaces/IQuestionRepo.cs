using Courses.DataAccessLayer.Models;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IQuestionRepo
    {
        IEnumerable<Question> GetQuestionsAndAnswersRealtedToExamByExamId(int examId);
    }

}

