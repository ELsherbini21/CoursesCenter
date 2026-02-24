namespace Courses.DataAccessLayer.Models.ChatModels
{

    namespace Courses.DataAccessLayer.Models.ChatModels
    {
        // Optional: Separate table for file attachments if you want more control
        public class FileAttachment : BaseEntity
        {
            public int MessageId { get; set; }
            public virtual Message Message { get; set; }

            public string FileName { get; set; }
            public string FilePath { get; set; }
            public string FileUrl { get; set; }
            public string FileType { get; set; } // image, video, audio, document
            public string MimeType { get; set; }
            public long FileSize { get; set; }
            public int? Width { get; set; }  // For images/videos
            public int? Height { get; set; } // For images/videos
            public int? Duration { get; set; } // For audio/videos in seconds

            // Thumbnail for images/videos
            public string? ThumbnailPath { get; set; }
            public string? ThumbnailUrl { get; set; }

            // Metadata
            public bool IsDeleted { get; set; }
            public DateTime? DeletedAt { get; set; }

            // Security
            public bool IsPublic { get; set; } = true;
            public string? AccessToken { get; set; } // For private files
        }
    }

}
