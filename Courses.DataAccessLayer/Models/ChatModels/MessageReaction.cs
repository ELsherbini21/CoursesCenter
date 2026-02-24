namespace Courses.DataAccessLayer.Models.ChatModels
{
    public class MessageReaction : BaseEntity
    {
        public int MessageId { get; set; }
        public string UserId { get; set; }
        public string Reaction { get; set; }
        public DateTime ReactedAt { get; set; }

        // Navigation properties
        public virtual Message Message { get; set; }
        public virtual AppUser User { get; set; }
    }
}
