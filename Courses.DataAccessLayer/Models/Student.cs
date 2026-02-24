namespace Courses.DataAccessLayer.Models
{
    public class Student : BaseEntity
    {

        public string AppUserId { get; set; }
        public virtual AppUser AppUser { get; set; }

        //public string Name { get; set; }

        //public int Age { get; set; }

        //public string PhoneNumber { get; set; }

        //public string Email { get; set; }

        //public int CityId { get; set; }
        //public virtual City City { get; set; }

        public virtual ICollection<StudentsCuorses> StudentsCuorses { get; set; }
            = new List<StudentsCuorses>();

        public virtual ICollection<StudentsTeachers> StudentsTeachers { get; set; }
            = new List<StudentsTeachers>();

        public virtual ICollection<StudentExam> StudentExams { get; set; } 
            = new List<StudentExam>();


    }
}
