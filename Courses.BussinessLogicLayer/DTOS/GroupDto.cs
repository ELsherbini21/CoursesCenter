namespace Dummy.NewProject.ViewModels.DTOS
{

    // For groups
    public class GroupDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string GroupImage { get; set; }
        public int UnreadCount { get; set; }
        public int MemberCount { get; set; }
        public DateTime CreatedAt { get; set; }
        public LastMessageDto LastMessage { get; set; }
    }
}
