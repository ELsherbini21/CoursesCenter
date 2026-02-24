using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Dummy.NewProject.ViewModels.DTOS;
using Dummy.NewProject.ViewModels.DTOS.Dummy.NewProject.ViewModels.DTOS;
using Microsoft.AspNetCore.Identity;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Webp;
using SixLabors.ImageSharp.Processing;
using System.Text.RegularExpressions;
using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Interfaces.Courses.BussinessLogicLayer.Interfaces;
namespace Dummy.NewProject.Helpers

{
    public class FileUploadService : IFileUploadService
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfiguration _configuration;
        private readonly List<string> _allowedImageExtensions = new() { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
        private readonly List<string> _allowedFileExtensions = new() { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".ppt", ".pptx", ".txt", ".zip", ".rar" };
        private readonly long _maxFileSize = 10 * 1024 * 1024; // 10MB

        public FileUploadService(IWebHostEnvironment env, IConfiguration configuration)
        {
            _env = env;
            _configuration = configuration;
        }

        public async Task<FileUploadResult> UploadFileAsync(IFormFile file, string uploadFolder = "uploads")
        {
            var result = new FileUploadResult();

            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    result.ErrorMessage = "No file selected";
                    return result;
                }

                if (file.Length > _maxFileSize)
                {
                    result.ErrorMessage = $"File size exceeds {_maxFileSize / (1024 * 1024)}MB limit";
                    return result;
                }

                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var contentType = file.ContentType;

                // Determine file type
                if (_allowedImageExtensions.Contains(fileExtension))
                {
                    result.FileType = "image";
                    // Generate thumbnail only for images
                    result.FileUrl = await GenerateThumbnailAsync(file);
                }
                else if (_allowedFileExtensions.Contains(fileExtension))
                {
                    result.FileType = "file";
                }
                else
                {
                    result.ErrorMessage = "File type not allowed";
                    return result;
                }

                // Create unique filename
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var folderPath = Path.Combine(_env.WebRootPath, uploadFolder, DateTime.Now.ToString("yyyy-MM"));

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Set result
                result.Success = true;
                result.FileName = file.FileName;
                result.FileSize = file.Length;
                result.FileUrl = $"/{uploadFolder}/{DateTime.Now.ToString("yyyy-MM")}/{fileName}";
                result.FileType = contentType;

                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = $"Upload failed: {ex.Message}";
                return result;
            }
        }
        // REPLACE your UploadChatFileAsync method in FileUploadService.cs with this:

        public async Task<FileUploadResult> UploadChatFileAsync(IFormFile file, string userId)
        {
            var result = new FileUploadResult();

            try
            {
                // Validate file
                if (file == null || file.Length == 0)
                {
                    result.ErrorMessage = "No file selected";
                    return result;
                }

                if (file.Length > _maxFileSize)
                {
                    result.ErrorMessage = $"File size exceeds {_maxFileSize / (1024 * 1024)}MB limit";
                    return result;
                }

                var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
                var contentType = file.ContentType;

                // Determine file type
                if (_allowedImageExtensions.Contains(fileExtension))
                {
                    result.FileType = "image";
                }
                else if (_allowedFileExtensions.Contains(fileExtension))
                {
                    result.FileType = "file";
                }
                else
                {
                    result.ErrorMessage = "File type not allowed";
                    return result;
                }

                // Create user-specific folder
                var userFolder = userId.Replace("-", "").Substring(0, 8);
                var fileName = $"{Guid.NewGuid()}{fileExtension}";
                var folderPath = Path.Combine(_env.WebRootPath, "chat-uploads", userFolder, DateTime.Now.ToString("yyyy-MM"));

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Set result
                result.Success = true;
                result.FileName = file.FileName;
                result.FileSize = file.Length;
                result.FileUrl = $"/chat-uploads/{userFolder}/{DateTime.Now.ToString("yyyy-MM")}/{fileName}";
                result.FileType = contentType;

                // Generate thumbnail for images
                if (result.FileType == "image")
                {
                    result.ThumbnailUrl = await GenerateThumbnailFromPathAsync(filePath);
                }

                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = $"Upload failed: {ex.Message}";
                return result;
            }
        }

        public async Task<FileUploadResult> UploadRecordingAsync(IFormFile audioFile, string userId)
        {
            var result = new FileUploadResult();

            try
            {
                // Validate file
                if (audioFile == null || audioFile.Length == 0)
                {
                    result.ErrorMessage = "No audio file selected";
                    return result;
                }

                if (audioFile.Length > _maxFileSize)
                {
                    result.ErrorMessage = $"File size exceeds {_maxFileSize / (1024 * 1024)}MB limit";
                    return result;
                }

                // Check if it's an audio file
                var contentType = audioFile.ContentType.ToLower();
                if (!contentType.StartsWith("audio/") && !contentType.Contains("ogg") && !contentType.Contains("webm"))
                {
                    result.ErrorMessage = "Only audio files are allowed";
                    return result;
                }

                // Create user-specific folder for recordings
                var userFolder = userId.Replace("-", "").Substring(0, 8);
                var fileName = $"recording_{DateTime.Now:yyyyMMddHHmmss}.webm";
                var folderPath = Path.Combine(_env.WebRootPath, "chat-uploads", "recordings", userFolder);

                if (!Directory.Exists(folderPath))
                    Directory.CreateDirectory(folderPath);

                var filePath = Path.Combine(folderPath, fileName);

                // Save file
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await audioFile.CopyToAsync(stream);
                }

                // Set result
                result.Success = true;
                result.FileType = "audio";
                result.FileName = fileName;
                result.FileSize = audioFile.Length;
                result.FileUrl = $"/chat-uploads/recordings/{userFolder}/{fileName}";
                result.FileType = contentType;

                return result;
            }
            catch (Exception ex)
            {
                result.ErrorMessage = $"Upload failed: {ex.Message}";
                return result;
            }
        }

        private async Task<string?> GenerateThumbnailAsync(IFormFile imageFile)
        {
            try
            {
                // Create a temporary file path
                var tempFileName = $"temp_{Guid.NewGuid()}{Path.GetExtension(imageFile.FileName)}";
                var tempFilePath = Path.Combine(Path.GetTempPath(), tempFileName);

                // Save the uploaded file temporarily
                using (var stream = new FileStream(tempFilePath, FileMode.Create))
                {
                    await imageFile.CopyToAsync(stream);
                }

                // Generate thumbnail from the temp file
                var thumbnailUrl = await GenerateThumbnailFromPathAsync(tempFilePath);

                // Clean up temp file
                try { File.Delete(tempFilePath); } catch { }

                return thumbnailUrl;
            }
            catch
            {
                return null;
            }
        }

        private async Task<string?> GenerateThumbnailFromPathAsync(string imagePath)
        {
            try
            {
                // Load the image from file
                using var image = await SixLabors.ImageSharp.Image.LoadAsync(imagePath);

                // Calculate thumbnail dimensions maintaining aspect ratio
                var thumbnailSize = 200;
                int width, height;

                if (image.Width > image.Height)
                {
                    width = thumbnailSize;
                    height = (int)(image.Height * ((float)thumbnailSize / image.Width));
                }
                else
                {
                    height = thumbnailSize;
                    width = (int)(image.Width * ((float)thumbnailSize / image.Height));
                }

                // Resize the image
                image.Mutate(x => x.Resize(width, height));

                // Create thumbnail filename and path
                var thumbnailName = $"thumb_{Guid.NewGuid()}.webp";
                var thumbFolderPath = Path.Combine(_env.WebRootPath, "uploads", "thumbnails", DateTime.Now.ToString("yyyy-MM"));

                if (!Directory.Exists(thumbFolderPath))
                    Directory.CreateDirectory(thumbFolderPath);

                var thumbFilePath = Path.Combine(thumbFolderPath, thumbnailName);

                // Save as WebP format for better compression
                await image.SaveAsync(thumbFilePath, new WebpEncoder());

                // Return the relative URL
                return $"/uploads/thumbnails/{DateTime.Now.ToString("yyyy-MM")}/{thumbnailName}";
            }
            catch
            {
                return null;
            }
        }

        public bool IsVideoLink(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            var videoDomains = new[]
            {
                "youtube.com",
                "youtu.be",
                "vimeo.com",
                "dailymotion.com",
                "twitch.tv",
                "facebook.com/watch",
                "tiktok.com",
                "netflix.com",
                "disneyplus.com",
                "hulu.com"
            };

            try
            {
                var uri = new Uri(url);
                var host = uri.Host.ToLower();

                // Check if domain is in our list of video domains
                foreach (var domain in videoDomains)
                {
                    if (host.Contains(domain))
                        return true;
                }

                // Also check common video URL patterns
                if (url.Contains("/watch?v=") || url.Contains("/v/") || url.Contains("youtube.com/embed/"))
                    return true;

                return false;
            }
            catch
            {
                // If URL parsing fails, do a simple string check
                return videoDomains.Any(domain => url.Contains(domain, StringComparison.OrdinalIgnoreCase));
            }
        }

        public string? ExtractVideoThumbnail(string videoUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(videoUrl))
                    return null;

                // YouTube
                if (videoUrl.Contains("youtube.com") || videoUrl.Contains("youtu.be"))
                {
                    var videoId = ExtractYoutubeId(videoUrl);
                    if (!string.IsNullOrEmpty(videoId))
                        return $"https://img.youtube.com/vi/{videoId}/hqdefault.jpg";
                }
                // Vimeo (requires API call, so we'll use a placeholder for now)
                else if (videoUrl.Contains("vimeo.com"))
                {
                    var vimeoId = ExtractVimeoId(videoUrl);
                    if (!string.IsNullOrEmpty(vimeoId))
                        return $"https://vumbnail.com/{vimeoId}.jpg";
                }
                // Dailymotion
                else if (videoUrl.Contains("dailymotion.com"))
                {
                    var dmId = ExtractDailymotionId(videoUrl);
                    if (!string.IsNullOrEmpty(dmId))
                        return $"https://www.dailymotion.com/thumbnail/video/{dmId}";
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string? ExtractYoutubeId(string url)
        {
            try
            {
                var patterns = new[]
                {
                    @"(?:youtube\.com\/(?:[^\/]+\/.+\/|(?:v|e(?:mbed)?)\/|.*[?&]v=)|youtu\.be\/)([^""&?\/\s]{11})",
                    @"youtube\.com\/watch\?v=([^""&?\/\s]{11})",
                    @"youtube\.com\/embed\/([^""&?\/\s]{11})",
                    @"youtu\.be\/([^""&?\/\s]{11})"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(url, pattern, RegexOptions.IgnoreCase);
                    if (match.Success && match.Groups.Count > 1)
                        return match.Groups[1].Value;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string? ExtractVimeoId(string url)
        {
            try
            {
                var patterns = new[]
                {
                    @"vimeo\.com\/(?:channels\/[^\/]+\/)?([0-9]+)",
                    @"vimeo\.com\/video\/([0-9]+)",
                    @"player\.vimeo\.com\/video\/([0-9]+)"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(url, pattern, RegexOptions.IgnoreCase);
                    if (match.Success && match.Groups.Count > 1)
                        return match.Groups[1].Value;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        private string? ExtractDailymotionId(string url)
        {
            try
            {
                var patterns = new[]
                {
                    @"dailymotion\.com\/video\/([^_]+)",
                    @"dailymotion\.com\/embed\/video\/([^_]+)",
                    @"dai\.ly\/([^_]+)"
                };

                foreach (var pattern in patterns)
                {
                    var match = Regex.Match(url, pattern, RegexOptions.IgnoreCase);
                    if (match.Success && match.Groups.Count > 1)
                        return match.Groups[1].Value;
                }

                return null;
            }
            catch
            {
                return null;
            }
        }

        public string GetFileIcon(string fileName)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return "bi-file-earmark";

            var extension = Path.GetExtension(fileName).ToLowerInvariant();

            return extension switch
            {
                ".pdf" => "bi-file-earmark-pdf",
                ".doc" or ".docx" => "bi-file-earmark-word",
                ".xls" or ".xlsx" => "bi-file-earmark-excel",
                ".ppt" or ".pptx" => "bi-file-earmark-ppt",
                ".zip" or ".rar" or ".7z" => "bi-file-earmark-zip",
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" => "bi-file-earmark-image",
                ".mp4" or ".avi" or ".mov" or ".wmv" or ".flv" => "bi-file-earmark-play",
                ".mp3" or ".wav" or ".ogg" or ".m4a" => "bi-file-earmark-music",
                ".txt" => "bi-file-earmark-text",
                ".html" or ".htm" => "bi-file-earmark-code",
                ".exe" => "bi-file-earmark-binary",
                _ => "bi-file-earmark"
            };
        }

        public string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            double len = bytes;
            int order = 0;

            while (len >= 1024 && order < sizes.Length - 1)
            {
                order++;
                len /= 1024;
            }

            return $"{len:0.##} {sizes[order]}";
        }

        public async Task<bool> DeleteFileAsync(string fileUrl)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileUrl))
                    return false;

                // Convert URL to physical path
                var relativePath = fileUrl.TrimStart('/');
                var fullPath = Path.Combine(_env.WebRootPath, relativePath);

                if (File.Exists(fullPath))
                {
                    File.Delete(fullPath);
                    return true;
                }

                return false;
            }
            catch
            {
                return false;
            }
        }

        public async Task CleanupOldFilesAsync(int daysOld = 30)
        {
            try
            {
                var uploadsPath = Path.Combine(_env.WebRootPath, "uploads");
                var chatUploadsPath = Path.Combine(_env.WebRootPath, "chat-uploads");
                var cutoffDate = DateTime.Now.AddDays(-daysOld);

                await CleanupDirectoryAsync(uploadsPath, cutoffDate);
                await CleanupDirectoryAsync(chatUploadsPath, cutoffDate);
            }
            catch
            {
                // Log error but don't throw
            }
        }

        private async Task CleanupDirectoryAsync(string directoryPath, DateTime cutoffDate)
        {
            if (!Directory.Exists(directoryPath))
                return;

            var files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);

            foreach (var file in files)
            {
                try
                {
                    var fileInfo = new FileInfo(file);
                    if (fileInfo.LastWriteTime < cutoffDate)
                    {
                        File.Delete(file);
                    }
                }
                catch
                {
                    // Skip files that can't be deleted
                }
            }
        }
    }






}


