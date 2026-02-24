namespace Dummy.NewProject.ViewModels.DTOS
{

    namespace Dummy.NewProject.ViewModels.DTOS
    {
        public class FileUploadResult
        {
            public bool Success { get; set; }
            public string? FileUrl { get; set; }
            public string? FileName { get; set; }
            public long FileSize { get; set; }
            public string? FileType { get; set; }
            public string? ThumbnailUrl { get; set; }  // ADD THIS
            public string? ErrorMessage { get; set; }

            // Helper method to create failed result
            public static FileUploadResult Failed(string errorMessage)
            {
                return new FileUploadResult
                {
                    Success = false,
                    ErrorMessage = errorMessage
                };
            }

            // Helper method to create successful result
            public static FileUploadResult Succeeded(string fileUrl, string fileName, long fileSize, string fileType, string? thumbnailUrl = null)
            {
                return new FileUploadResult
                {
                    Success = true,
                    FileUrl = fileUrl,
                    FileName = fileName,
                    FileSize = fileSize,
                    FileType = fileType,
                    ThumbnailUrl = thumbnailUrl
                };
            }
        }
    }
}
