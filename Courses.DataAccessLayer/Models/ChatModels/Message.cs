using Courses.DataAccessLayer.Data.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Courses.DataAccessLayer.Models.ChatModels
{
    // it's norma the message have message details 
    public class Message : BaseEntity
    {
        public string SendUserId { get; set; }
        public int GroupId { get; set; }
        public string MessageText { get; set; }
        public MessageType MessageType { get; set; }
        public string ?FileUrl { get; set; }
        public string ?FileName { get; set; }
        public long? FileSize { get; set; }
        public string ?ThumbnailUrl { get; set; }
        public DateTime DateTimeOfSendingMessage { get; set; }
        public bool IsDeleted { get; set; }
        public string? DeletedByUserId { get; set; }
        public DateTime? DeletedAt { get; set; }

        // Navigation properties
        public virtual AppUser Sender { get; set; }
        public virtual Group Group { get; set; }
        public virtual ICollection<MessageReaction> Reactions { get; set; }
        public virtual ICollection<MessageDetails> MessageDetails { get; set; }
    }
}
