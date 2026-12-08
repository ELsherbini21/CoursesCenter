using Microsoft.AspNetCore.Identity;

namespace Courses.DataAccess.Entities;

public class AppUser : IdentityUser
{
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public bool IsAgree { get; set; }
    public int Age { get; set; }
    public int CityId { get; set; }
    public City City { get; set; } = null!;
    public string? ProfilePicturePath { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastLoginDate { get; set; }

    public string FullName => $"{FirstName} {LastName}".Trim();
}
