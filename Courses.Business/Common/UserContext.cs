namespace Courses.Business.Common;

/// <summary>Who is asking. Services use it to check that the user may touch the data.</summary>
public record UserContext(string UserId, bool IsAdmin, bool IsTeacher, bool IsStudent);
