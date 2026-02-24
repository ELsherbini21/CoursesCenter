using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IGroupRepo
    {
        Task CreateTeacherOfCourseAutomaticDependingOnUserSignUp(Teacher teacher);

    }

}

