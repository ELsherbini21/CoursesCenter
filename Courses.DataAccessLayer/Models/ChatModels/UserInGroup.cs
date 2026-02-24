namespace Courses.DataAccessLayer.Models.ChatModels
{
    public class UserInGroup : BaseEntity
    {
        public int GroupId { get; set; }
        public string AppUserId { get; set; }
        public bool IsAdmin { get; set; }
        public DateTime JoinedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual Group Group { get; set; }
        public virtual AppUser AppUser { get; set; }


    }

}
