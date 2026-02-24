namespace Courses.DataAccessLayer.Models.ChatModels
{
    public class UserConnectionId : BaseEntity
    {
        public string AppUserId { get; set; }

        public virtual AppUser AppUser { get; set; }

        public string ConnectionId { get; set; }
    }

}
