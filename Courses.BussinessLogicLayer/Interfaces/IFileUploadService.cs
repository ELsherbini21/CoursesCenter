using Dummy.NewProject.ViewModels.DTOS;
using Microsoft.AspNetCore.Http;

namespace Courses.BussinessLogicLayer.Interfaces
{
    using Dummy.NewProject.ViewModels.DTOS;
    using Dummy.NewProject.ViewModels.DTOS.Dummy.NewProject.ViewModels.DTOS;
    using Microsoft.AspNetCore.Http;

    namespace Courses.BussinessLogicLayer.Interfaces
    {
        public interface IFileUploadService
        {
            /// <summary>
            /// Upload a general file
            /// </summary>
            Task<FileUploadResult> UploadFileAsync(IFormFile file, string uploadFolder = "uploads");

            /// <summary>
            /// Upload a chat-specific file
            /// </summary>
            Task<FileUploadResult> UploadChatFileAsync(IFormFile file, string userId);

            /// <summary>
            /// Upload an audio recording
            /// </summary>
            Task<FileUploadResult> UploadRecordingAsync(IFormFile audioFile, string userId);

            /// <summary>
            /// Check if URL is a video link
            /// </summary>
            bool IsVideoLink(string url);

            /// <summary>
            /// Extract video thumbnail from URL
            /// </summary>
            string? ExtractVideoThumbnail(string videoUrl);

            /// <summary>
            /// Get Bootstrap icon class for file type
            /// </summary>
            string GetFileIcon(string fileName);

            /// <summary>
            /// Format file size to human-readable string
            /// </summary>
            string FormatFileSize(long bytes);

            /// <summary>
            /// Delete a file
            /// </summary>
            Task<bool> DeleteFileAsync(string fileUrl);

            /// <summary>
            /// Cleanup old files
            /// </summary>
            Task CleanupOldFilesAsync(int daysOld = 30);
        }
   
    }



}

