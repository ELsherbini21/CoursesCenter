using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Business.Dtos;

public record CourseListItem(
    int Id, string Name, int TotalHoursPerMonth, decimal Price,
    DateOnly StartDate, DateOnly EndDate, int TeacherCount, int StudentCount);

public class CourseForm : IValidatableObject
{
    public int Id { get; set; }

    [Required, StringLength(60, MinimumLength = 3)]
    [Remote(action: "ValidateName", controller: "Course", AdditionalFields = nameof(Id))]
    public string Name { get; set; } = string.Empty;

    [Range(8, 180), Display(Name = "Hours per month")]
    public int TotalHoursPerMonth { get; set; } = 20;

    [Range(0, 100000), Display(Name = "Price (EGP)")]
    public decimal Price { get; set; }

    [Required, DataType(DataType.Date), Display(Name = "Start date")]
    public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    [Required, DataType(DataType.Date), Display(Name = "End date")]
    public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddMonths(2));

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
            yield return new ValidationResult("The end date must be after the start date.", [nameof(EndDate)]);
    }
}

public record StudentListItem(
    int Id, string FullName, string Email, string? Phone, string City,
    int CourseCount, int UnpaidCount, string? PictureUrl);

public record EnrollmentItem(int Id, int CourseId, string CourseName, string TeacherName, bool IsPaid);

public record TeacherOption(int Id, int CourseId, string Name);

public record StudentDetails(
    int Id, string UserId, string FullName, string Email, string? Phone, int Age, string City, string? PictureUrl,
    List<EnrollmentItem> Enrollments, List<Lookup> AvailableCourses, List<TeacherOption> AvailableTeachers);

public record TeacherListItem(
    int Id, string FullName, string Email, string? Phone, int CourseId, string CourseName,
    int StudentCount, int ExamCount, string? PictureUrl);

public record UnassignedTeacher(string UserId, string FullName, string Email);
