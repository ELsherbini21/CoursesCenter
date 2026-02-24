namespace Dummy.PersentLayer.Models
{


    public class ReactionViewModel
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Reaction { get; set; } = string.Empty;
        public DateTime ReactedAt { get; set; }
    }

}
