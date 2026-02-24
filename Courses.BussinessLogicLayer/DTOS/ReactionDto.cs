namespace Dummy.NewProject.ViewModels.DTOS
{
    // For reactions
    public class ReactionDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
        public DateTime ReactedAt { get; set; }
    }
}
