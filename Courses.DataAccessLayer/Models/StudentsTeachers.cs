namespace Courses.DataAccessLayer.Models
{
    public class StudentsTeachers : BaseEntity
    {
        public int StudentId { get; set; }
        public virtual Student Student { get; set; }

        public int TeacherId { get; set; }
        public virtual Teacher Teacher { get; set; }
    }
}
