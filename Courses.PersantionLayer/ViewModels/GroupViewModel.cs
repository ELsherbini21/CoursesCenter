namespace Dummy.PersentLayer.Models
{
    public class GroupViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? GroupImage { get; set; }
        public string LastMessagePreview { get; set; } = string.Empty;
        public DateTime? LastMessageTime { get; set; }
        public int UnreadCount { get; set; }
        public bool IsActive { get; set; }
    }
}
