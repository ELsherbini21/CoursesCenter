using Courses.DataAccessLayer.Models;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Dummy.PersentLayer.Models
{
    public class CourseViewModel
    {
        public CourseViewModel()
        {

        }
        public CourseViewModel(Course course)
        {
            this.Id = course.Id;
            this.Name = course.Name;
            this.TotalHoursPerMonth = course.TotalHoursPerMonth;
            this.Salary = course.Salary;
            this.StartDate = course.StartDate;
            this.EndDate = course.EndDate;
        }

        public int Id { get; set; }

        [Required]
        [StringLength(40, ErrorMessage = "Length of Name must between 10 And 40")]
        [Remote(action: "ValidateCourseNameIfExist", controller: "Course", AdditionalFields = "Id")]
        public string Name { get; set; }

        [Required]
        [Range(8, (30 * 24) / 4)]
        public int TotalHoursPerMonth { get; set; }

        [Required]
        [DataType(DataType.Currency)]
        public double Salary { get; set; }

        public int? NumberOfTeachers { get; set; }

        public int? NumberOfStudents { get; set; }

        public Course CourseModelToReturn() => new Course()
        {
            Id = this.Id,
            Name = this.Name,
            Salary = this.Salary,
            TotalHoursPerMonth = this.TotalHoursPerMonth,
            StartDate = this.StartDate,
            EndDate = this.EndDate
        };

        [Required]
        [DataType(DataType.Date)]
        public DateOnly StartDate { get; set; }

        [Required]
        [DataType(DataType.Date)]
        public DateOnly EndDate { get; set; }
    }

}
