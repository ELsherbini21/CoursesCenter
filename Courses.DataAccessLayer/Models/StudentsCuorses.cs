namespace Courses.DataAccessLayer.Models
{
    public class StudentsCuorses : BaseEntity
    {
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int CourseId { get; set; }
        public virtual Course Course { get; set; }

        public bool IsStudentCompletePaid { get; set; }

    }
}
