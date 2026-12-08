namespace Courses.DataAccess.Entities;

/// <summary>A chat group. Each teacher has one.</summary>
public class Group : BaseEntity
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string CreatedByUserId { get; set; } = string.Empty;
    public AppUser CreatedBy { get; set; } = null!;
    public int? TeacherId { get; set; }
    public Teacher? Teacher { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<UserInGroup> Members { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
