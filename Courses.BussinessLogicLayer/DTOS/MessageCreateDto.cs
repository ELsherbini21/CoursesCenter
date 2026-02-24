using Courses.DataAccessLayer.Data.Enums;

namespace Dummy.NewProject.ViewModels.DTOS
{
    public class MessageCreateDto
    {
        public string SenderId { get; set; }
        public int GroupId { get; set; }
        public string Content { get; set; }
        public MessageType MessageType { get; set; } = MessageType.Text;
        public string? FileUrl { get; set; }
        public string? FileName { get; set; }
        public long? FileSize { get; set; }
        public string? ThumbnailUrl { get; set; }
    }
}
