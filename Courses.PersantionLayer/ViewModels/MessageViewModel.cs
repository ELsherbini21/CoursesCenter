using System.ComponentModel.DataAnnotations.Schema;

namespace Dummy.PersentLayer.Models
{
      public class MessageViewModel
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderInitials { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }
        public string? FileSizeFormatted { get; set; }
        public string FileIcon { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public DateTime SentTime { get; set; }
        public bool IsCurrentUser { get; set; }
        public bool IsDeleted { get; set; }
        public List<ReactionViewModel> Reactions { get; set; } = new();
    }


    public class MemberViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public bool IsAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? LastSeen { get; set; }
    }


    public class StatisticsViewModel
    {
        public int TotalMessages { get; set; }
        public int TotalMembers { get; set; }
        public int ActiveMembers { get; set; }
        public int MessagesToday { get; set; }
        public int MessagesThisWeek { get; set; }
        public int MessagesThisMonth { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? LastMessageAt { get; set; }
    }
}
