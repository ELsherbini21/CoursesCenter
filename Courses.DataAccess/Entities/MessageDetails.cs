namespace Courses.DataAccess.Entities;

/// <summary>Read receipt: one row per message per receiver.</summary>
public class MessageDetails : BaseEntity
{
    public int MessageId { get; set; }
    public Message Message { get; set; } = null!;
    public string ReceiverUserId { get; set; } = string.Empty;
    public AppUser Receiver { get; set; } = null!;
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}
