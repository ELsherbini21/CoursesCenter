namespace Courses.DataAccess.Entities;

public class UserInGroup : BaseEntity
{
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public string AppUserId { get; set; } = string.Empty;
    public AppUser AppUser { get; set; } = null!;
    public bool IsAdmin { get; set; }
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}
