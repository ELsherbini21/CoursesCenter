using Courses.DataAccessLayer.Models;

namespace Dummy.PersentLayer.Models
{
    public class StudentCourseAndTeacherViewModels
    {
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public bool IsStudentCompletePaid { get; set; }


    }


}
