namespace Courses.DataAccess;

/// <summary>The one place that turns a percentage into a grade. Used by exam grading and by the seeder.</summary>
public static class GradeScale
{
    private const decimal PassPercentage = 60;

    public static string For(decimal percentage) => percentage switch
    {
        >= 90 => "A+",
        >= 80 => "A",
        >= 70 => "B",
        >= 60 => "C",
        >= 50 => "D",
        _ => "F"
    };

    public static bool IsPass(decimal percentage) => percentage >= PassPercentage;
}
