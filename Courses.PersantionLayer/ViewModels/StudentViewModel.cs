using Courses.DataAccessLayer.Models;

namespace Dummy.PersentLayer.Models
{

    public class StudentViewModel
    {
        public StudentViewModel()
        {

        }

        public StudentViewModel(Student student)
        {
            this.Id = student.Id;


            this.StudentsTeachers = student.StudentsTeachers;

            //// Fix: Check all courses, safe null handling
            //this.IsStudentCompletePaid = student.StudentsCuorses != null
            //    && student.StudentsCuorses.All(sc => sc.IsStudentCompletePaid);


        }

        public int Id { get; set; }

        public string Name { get; set; }

        public int Age { get; set; }



        public string PhoneNumber { get; set; }


        public string Email { get; set; }

        public List<StudentsCoursesViewModel> StudentCoursesViewModel { get; set; } = new List<StudentsCoursesViewModel>();

        public ICollection<StudentsTeachers> StudentsTeachers { get; set; } = new List<StudentsTeachers>();

        public int TeacherId { get; set; }

        public int CourseId { get; set; }
        public int CityId { get; set; }
        public string? City { get; set; }

        public bool IsStudentCompletePaid { get; set; }

        public string? ImageUrlPath { get; set; }

        public string ? AppUserId{ get; set; }

        public Student StudentModelToReturn() => new Student
        {
            Id = this.Id
        };

        public void AssignStudentCoursesToStudentCoursesViewModel(List<StudentsCuorses> studentsCuorses)
        {
            foreach (var sc in studentsCuorses)
                this.StudentCoursesViewModel.Add(new StudentsCoursesViewModel() { Id = sc.Id, StudentId = sc.StudentId, CourseId = sc.CourseId, IsStudentCompletePaid = sc.IsStudentCompletePaid });
        }

        public List<StudentsCuorses> AssignStudentCoursesViewModelToStudentCourses(List<StudentsCoursesViewModel> studentsCuorsesViewModel)
        {
            var ListOfStudentCuorses = new List<StudentsCuorses>();

            foreach (var sc in studentsCuorsesViewModel)
                ListOfStudentCuorses.Add(new StudentsCuorses() { Id = sc.Id, StudentId = sc.StudentId, CourseId = sc.CourseId, IsStudentCompletePaid = sc.IsStudentCompletePaid });

            return ListOfStudentCuorses;
        }


    }

}
