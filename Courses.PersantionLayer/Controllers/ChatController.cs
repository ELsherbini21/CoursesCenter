using Courses.BusinessLogicLayer.Services.Chat;
using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Repos;
using Courses.DataAccessLayer.Data.Enums;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Courses.Web.Hubs;
using Dummy.NewProject.ViewModels;
using Dummy.NewProject.ViewModels.DTOS;
using Dummy.PersentLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Courses.Web.Controllers
{
    [Authorize]
    [Route("Chat")]
    public class ChatController : Controller
    {
        private readonly IChatService _chatService;
        private readonly IHubContext<ChatHub> _hubContext;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ChatController> _logger;
        private readonly IUnitOfWork _unitOfWork;

        public ChatController(
            IChatService chatService,
            IHubContext<ChatHub> hubContext,
            UserManager<AppUser> userManager,
            ILogger<ChatController> logger,
            IUnitOfWork unitOfWork)
        {
            _chatService = chatService;
            _hubContext = hubContext;
            _userManager = userManager;
            _logger = logger;
            _unitOfWork = unitOfWork;
        }

        [HttpGet]
        [Route("")]
        [Route("Index")]
        public async Task<IActionResult> Index(int? groupId)
        {
            try
            {
                var currentUser = await _userManager.GetUserAsync(User);
                var currentUserId = currentUser?.Id;

                if (string.IsNullOrEmpty(currentUserId))
                    return RedirectToAction("Login", "Account");

                var viewModel = new ChatIndexViewModel
                {
                    MaxFileSizeMB = 50,
                    ActiveGroupId = groupId ?? 0
                };

                // Check if user is Admin
                var isAdmin = await _userManager.IsInRoleAsync(currentUser, "Admin");

                // Get user's groups (admin is already member of all groups from seeding)
                var groups = await _chatService.GetUserGroupsAsync(currentUserId);

                // Log for debugging
                if (isAdmin)
                {
                    _logger.LogInformation($"Admin {currentUser.UserName} is viewing {groups.Count} groups");
                }

                // Remove duplicates by grouping by ID and taking the first
                var uniqueGroups = groups
                    .GroupBy(g => g.Id)
                    .Select(g => g.First())
                    .ToList();

                // Map to view model
                viewModel.AvailableGroups = uniqueGroups.Select(g => new GroupViewModel
                {
                    Id = g.Id,
                    Name = g.Name,
                    Description = g.Description,
                    GroupImage = g.GroupImage,
                    LastMessagePreview = g.LastMessage?.Content?.Length > 30 ?
                        g.LastMessage.Content.Substring(0, 30) + "..." : g.LastMessage?.Content ?? "No messages yet",
                    LastMessageTime = g.LastMessage?.SentTime,
                    UnreadCount = g.UnreadCount,
                    IsActive = g.Id == groupId
                }).ToList();

                // Load active group details if a group is selected
                if (groupId.HasValue && groupId > 0)
                {
                    var activeGroup = uniqueGroups.FirstOrDefault(g => g.Id == groupId);
                    if (activeGroup != null)
                    {
                        await LoadActiveGroupData(viewModel, activeGroup, currentUserId);
                    }
                }

                // Pass admin status to view using ViewBag
                ViewBag.IsAdmin = isAdmin;
                ViewBag.CurrentUserName = currentUser.UserName;

                return View(viewModel);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading chat index");
                return View("Error", new ErrorViewModel
                {
                    Message = "Error loading chat. Please try again.",
                    RequestId = HttpContext.TraceIdentifier
                });
            }
        }

        private async Task LoadActiveGroupData(ChatIndexViewModel viewModel, GroupDto activeGroup, string currentUserId)
        {
            viewModel.ActiveGroupName = activeGroup.Name;
            viewModel.ActiveGroupImage = activeGroup.GroupImage;

            // Load messages
            var messages = await _chatService.GetGroupMessagesAsync(activeGroup.Id, 1, 100);
            viewModel.Messages = messages.Select(m => new MessageViewModel
            {
                Id = m.Id,
                SenderId = m.SenderId,
                SenderName = m.SenderName,
                SenderInitials = GetInitials(m.SenderName),
                Content = m.Content,
                MessageType = m.MessageType,
                FileUrl = m.FileUrl,
                FileName = m.FileName,
                FileIcon = GetFileIcon(m.FileName, m.MessageType),
                SentTime = m.SentTime,
                IsCurrentUser = m.SenderId == currentUserId,
                IsDeleted = m.IsDeleted,
            }).ToList();

            // Load members
            var members = await _chatService.GetGroupMembersAsync(activeGroup.Id);
            viewModel.Members = members.Select(m => new MemberViewModel
            {
                UserId = m.UserId,
                UserName = m.UserName,
                Email = m.Email,
                IsAdmin = m.IsAdmin,
                JoinedAt = m.JoinedAt,
                LastSeen = m.LastSeen
            }).ToList();
        }

        [HttpPost]
        [Route("UploadFile")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadFile(IFormFile file, int groupId)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { success = false, error = "No file uploaded" });

                var currentUserId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized(new { success = false, error = "User not authenticated" });

                // 50 MB limit
                const long maxFileSize = 50 * 1024 * 1024;
                if (file.Length > maxFileSize)
                    return BadRequest(new { success = false, error = "File size exceeds 50 MB limit" });

                // Simple upload logic
                var fileName = file.FileName;
                var fileUrl = $"/uploads/{Guid.NewGuid()}_{fileName}";
                var fileType = Path.GetExtension(fileName).ToLower() switch
                {
                    ".jpg" or ".jpeg" or ".png" or ".gif" => "Image",
                    ".mp4" or ".avi" or ".mov" => "Video",
                    ".mp3" or ".wav" or ".ogg" => "Audio",
                    _ => "File"
                };

                return Ok(new
                {
                    success = true,
                    fileInfo = new
                    {
                        fileUrl = fileUrl,
                        fileName = fileName,
                        fileSize = file.Length,
                        fileSizeFormatted = FormatFileSize(file.Length),
                        fileType = fileType
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading file");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        [HttpPost]
        [Route("UploadRecording")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadRecording(IFormFile file, int groupId)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest(new { success = false, error = "No recording uploaded" });

                var currentUserId = _userManager.GetUserId(User);
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized(new { success = false, error = "User not authenticated" });

                // 10 MB limit for recordings
                const long maxFileSize = 10 * 1024 * 1024;
                if (file.Length > maxFileSize)
                    return BadRequest(new { success = false, error = "Recording size exceeds 10 MB limit" });

                var validExtensions = new[] { ".mp3", ".wav", ".ogg", ".m4a", ".webm" };
                var ext = Path.GetExtension(file.FileName).ToLower();

                if (!validExtensions.Contains(ext))
                    return BadRequest(new { success = false, error = "Invalid audio format" });

                var fileName = $"recording_{DateTime.Now:yyyyMMdd_HHmmss}{ext}";
                var fileUrl = $"/uploads/recordings/{Guid.NewGuid()}_{fileName}";

                return Ok(new
                {
                    success = true,
                    fileInfo = new
                    {
                        fileUrl = fileUrl,
                        fileName = fileName,
                        fileSize = file.Length,
                        fileSizeFormatted = FormatFileSize(file.Length),
                        fileType = "VoiceRecording"
                    }
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading recording");
                return BadRequest(new { success = false, error = ex.Message });
            }
        }

        #region Helper Methods

        private string GetInitials(string name)
        {
            if (string.IsNullOrWhiteSpace(name)) return "??";
            var parts = name.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1)
                return (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();
            return name.Length > 1 ? name.Substring(0, 2).ToUpper() : name.ToUpper();
        }

        private string GetFileIcon(string fileName, string messageType)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                return GetDefaultIcon(messageType);

            var ext = Path.GetExtension(fileName).ToLower();
            return ext switch
            {
                ".pdf" => "bi-file-earmark-pdf",
                ".doc" or ".docx" => "bi-file-earmark-word",
                ".xls" or ".xlsx" => "bi-file-earmark-excel",
                ".ppt" or ".pptx" => "bi-file-earmark-ppt",
                ".zip" or ".rar" or ".7z" => "bi-file-earmark-zip",
                ".jpg" or ".jpeg" or ".png" or ".gif" or ".bmp" or ".webp" => "bi-file-earmark-image",
                ".mp4" or ".avi" or ".mov" or ".wmv" or ".mkv" => "bi-file-earmark-play",
                ".mp3" or ".wav" or ".ogg" or ".m4a" or ".flac" => "bi-file-earmark-music",
                ".txt" => "bi-file-earmark-text",
                _ => "bi-file-earmark"
            };
        }

        private string GetDefaultIcon(string messageType)
        {
            return messageType?.ToLower() switch
            {
                "image" => "bi-file-earmark-image",
                "videolink" => "bi-file-earmark-play",
                "voicerecording" => "bi-file-earmark-music",
                "file" => "bi-file-earmark",
                _ => "bi-file-earmark-text"
            };
        }

        private string FormatFileSize(long bytes)
        {
            if (bytes == 0) return "0 B";
            const int scale = 1024;
            string[] sizes = { "B", "KB", "MB", "GB", "TB" };
            int order = (int)Math.Log(bytes, scale);
            double num = Math.Round(bytes / Math.Pow(scale, order), 2);
            return $"{num} {sizes[order]}";
        }



        #endregion
    }
}
