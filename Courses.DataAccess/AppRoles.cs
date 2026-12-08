namespace Courses.DataAccess;

/// <summary>The three built-in roles. Use these constants instead of writing the names by hand.</summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Teacher = "Teacher";
    public const string Student = "Student";
    public const string AdminOrTeacher = Admin + "," + Teacher;

    public static readonly string[] All = [Admin, Teacher, Student];
}
