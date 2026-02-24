namespace Courses.DataAccessLayer.Models
{
    public class Course : BaseEntity
    {
        public string Name { get; set; }

        public int TotalHoursPerMonth { get; set; }

        public DateOnly StartDate { get; set; }

        public DateOnly EndDate { get; set; }

        public double Salary { get; set; }

        public virtual ICollection<Teacher> Teachers { get; set; } = new List<Teacher>();

        public virtual ICollection<StudentsCuorses> StudentsCuorses { get; set; }
            = new List<StudentsCuorses>();


        public virtual List<Exam> Exams { get; set; } = new List<Exam>();

    }
}
