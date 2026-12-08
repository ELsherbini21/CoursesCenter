namespace Courses.DataAccess.Entities;

public class MessageReaction : BaseEntity
{
    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;
    public string UserId { get; set; } = string.Empty;
    public AppUser User { get; set; } = null!;
    public string Reaction { get; set; } = string.Empty;
    public DateTime ReactedAt { get; set; } = DateTime.UtcNow;
}
