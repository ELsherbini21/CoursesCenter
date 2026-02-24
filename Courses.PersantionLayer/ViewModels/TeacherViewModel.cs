using Courses.DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Dummy.PersentLayer.Models
{
    public class TeacherViewModel
    {
        public TeacherViewModel()
        {

        }

        public TeacherViewModel(Teacher teacher)
        {
            this.Id = teacher.Id;

            this.CourseId = teacher.CourseId;

            this.Course = teacher.Course.Name;


            this.NumberOfStudentsPerTeacher = teacher.NumberOfStudentsPerTeacher;
        }

        public int Id { get; set; }

        [Required]
        [StringLength(40, MinimumLength = 10, ErrorMessage = "Length of Name must between 10 And 40")]
        [Display(Name = "Full Name")]
        public string Name { get; set; }

        [Required]
        [Range(10, 100, ErrorMessage = "Age must between 10 And 100")]
        public int Age { get; set; }


        [Phone]
        [Required(ErrorMessage = "Phone number is required.")]
        [RegularExpression(@"^01[0125][0-9]{8}$", ErrorMessage = "Invalid Egyptian phone number.")]
        public string PhoneNumber { get; set; }



        [Required]
        [DataType(DataType.EmailAddress, ErrorMessage = "This Email is Invalid ")]
        [Remote(action: "ValidateTeacherEmail", controller: "Teacher", AdditionalFields = "Id")]
        public string Email { get; set; }

        public int? NumberOfStudentsPerTeacher { get; set; }


        public int CourseId { get; set; }
        public string? Course { get; set; }

        public int CityId { get; set; }
        public string? City { get; set; }

        public string? ProfilePictureUrl { get; set; }

        public string? AppUserId{ get; set; }

        public Teacher TeacherModelToReturn() => new Teacher
        {
            Id = this.Id,

            CourseId = this.CourseId

        };


    }
}
