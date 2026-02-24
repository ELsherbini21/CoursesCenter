namespace Courses.DataAccessLayer.Models.ChatModels
{
    public class MessageDetails : BaseEntity
    {
        public string RecieverUserId { get; set; }
        public virtual AppUser Receiver { get; set; }

        public bool IsRead { get; set; } = false;
        public DateTime? ReadAt { get; set; }

        public int MessageId { get; set; }
        public virtual Message Message { get; set; }
    }

}
