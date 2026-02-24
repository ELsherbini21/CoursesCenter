namespace Dummy.NewProject.ViewModels.DTOS
{
    // For returning messages
    public class MessageDto
    {
        public int Id { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string SenderName { get; set; } = string.Empty;
        public string SenderInitials { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public string MessageType { get; set; } = string.Empty;
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }  // ADD THIS
        public string? FileSizeFormatted { get; set; }
        public string? ThumbnailUrl { get; set; }  // ADD THIS
        public DateTime SentTime { get; set; }
        public bool IsCurrentUser { get; set; }
        public bool IsDeleted { get; set; }
        public List<ReactionDto> Reactions { get; set; } = new();
    }
}
