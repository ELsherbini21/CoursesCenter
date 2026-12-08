using Courses.DataAccess.Enums;

namespace Courses.DataAccess.Entities;

public class Message : BaseEntity
{
    public string SenderId { get; set; } = string.Empty;
    public AppUser Sender { get; set; } = null!;
    public int GroupId { get; set; }
    public Group Group { get; set; } = null!;
    public string Text { get; set; } = string.Empty;
    public MessageType Type { get; set; } = MessageType.Text;
    public string? FileUrl { get; set; }
    public string? FileName { get; set; }
    public long? FileSize { get; set; }
    public DateTime SentAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
    public string? DeletedByUserId { get; set; }
    public AppUser? DeletedBy { get; set; }
    public DateTime? DeletedAt { get; set; }

    public ICollection<MessageReaction> Reactions { get; set; } = [];
    public ICollection<MessageDetails> Details { get; set; } = [];
}
