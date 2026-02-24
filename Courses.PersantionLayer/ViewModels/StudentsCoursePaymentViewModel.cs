using Courses.DataAccessLayer.Models;

namespace Dummy.PersentLayer.Models
{
    public class StudentsCoursePaymentViewModel
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public List<StudentsCoursesViewModel> StudentCoursesViewModel { get; set; } = new List<StudentsCoursesViewModel>();

        public ICollection<StudentsTeachers> StudentsTeachers { get; set; } = new List<StudentsTeachers>();

    }

}
