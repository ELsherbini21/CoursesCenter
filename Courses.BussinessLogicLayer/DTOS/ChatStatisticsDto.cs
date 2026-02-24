namespace Dummy.NewProject.ViewModels.DTOS
{
    // For statistics
    public class ChatStatisticsDto
    {
        public int GroupId { get; set; }
        public string GroupName { get; set; }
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
