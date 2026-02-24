namespace Courses.DataAccessLayer.Models
{
    public class Teacher : BaseEntity
    {

        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }


        public int? NumberOfStudentsPerTeacher { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public virtual ICollection<StudentsTeachers> StudentsTeachers { get; set; } = new List<StudentsTeachers>();

        public virtual ICollection<Exam> Exams{ get; set; } = new List<Exam>();


    }


}
