using Courses.DataAccessLayer.Models;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IExamRepo : IGenericRepo<Exam>
    {
        IEnumerable<Exam> GetExamWithQuestions(int courseId);
    }
}

