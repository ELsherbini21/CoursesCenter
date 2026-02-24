using Courses.DataAccessLayer.Models;

namespace Dummy.PersentLayer.Models
{
    public class StudentCuorsesViewModel
    {
        public StudentCuorsesViewModel()
        {

        }
        public StudentCuorsesViewModel(StudentsCuorses studentsCuorses)
        {
            this.Id = studentsCuorses.Id;
            this.StudentId = studentsCuorses.StudentId;
            this.Student = studentsCuorses.Student;
            this.CourseId = studentsCuorses.CourseId;
            this.Course = studentsCuorses.Course;
            this.IsStudentCompletePaid = studentsCuorses.IsStudentCompletePaid;
        }

        public int Id { get; set; }

        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public bool IsStudentCompletePaid { get; set; }

    }


}
