namespace Dummy.NewProject.ViewModels.DTOS
{
    // For group members
    public class GroupMemberDto
    {
        public string UserId { get; set; }
        public string UserName { get; set; }
        public string Email { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? LastSeen { get; set; }
    }
}
