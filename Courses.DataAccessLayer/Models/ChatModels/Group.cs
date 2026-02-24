namespace Courses.DataAccessLayer.Models.ChatModels
{
    public class Group : BaseEntity
    {
        public string GroupName { get; set; }
        public string? Description { get; set; }
        public string? GroupImage { get; set; }
        public string CreatedByUserId { get; set; }
        public int? TeacherId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public bool IsActive { get; set; }

        // Navigation properties
        public virtual ICollection<UserInGroup> Members { get; set; }
        public virtual ICollection<Message> Messages { get; set; }
    }


}
