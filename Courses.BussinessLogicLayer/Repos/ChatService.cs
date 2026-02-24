using Courses.BussinessLogicLayer.Interfaces;
using Courses.BussinessLogicLayer.Interfaces.Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Dummy.NewProject.ViewModels.DTOS;
using Dummy.NewProject.ViewModels.DTOS.Dummy.NewProject.ViewModels.DTOS;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Logging;
using System.Linq.Expressions;

namespace Courses.BusinessLogicLayer.Services.Chat
{
    public class ChatService : IChatService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IFileUploadService  _fileUploadService;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ChatService> _logger;
        private readonly IGroupValidationService? _groupValidationService;

        public ChatService(
            IUnitOfWork unitOfWork,
            IFileUploadService fileUploadService,
            UserManager<AppUser> userManager,
            ILogger<ChatService> logger,
            IGroupValidationService? groupValidationService = null)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _fileUploadService = fileUploadService ?? throw new ArgumentNullException(nameof(fileUploadService));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            _groupValidationService = groupValidationService;
        }

        #region Message Operations

        public async Task<MessageDto> SendMessageAsync(MessageCreateDto messageDto)
        {
            ValidateMessageDto(messageDto);

            await ValidateGroupMembership(messageDto.GroupId, messageDto.SenderId);

            var message = await CreateMessageEntity(messageDto);

            _unitOfWork.Repo<Message>().Add(message);

            _unitOfWork.Commit();

            await CreateMessageDetailsForGroupMembers(message, messageDto);

            _unitOfWork.Commit();

            return await MapMessageToDto(message, messageDto.SenderId);
        }

        public async Task<bool> DeleteMessageAsync(int messageId, string userId)
        {
            if (messageId <= 0)
                throw new ArgumentException("Invalid message ID", nameof(messageId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            var message = _unitOfWork.Repo<Message>().GetById(messageId);

            if (message == null)
                throw new KeyNotFoundException($"Message with ID {messageId} not found");

            // Check if user is the sender or group admin
            var isSender = message.SendUserId == userId;
            var isGroupAdmin = await IsGroupAdminAsync(message.GroupId, userId);

            if (!isSender && !isGroupAdmin)
                throw new UnauthorizedAccessException("You don't have permission to delete this message");

            // Soft delete by marking as deleted
            message.IsDeleted = true;
            message.DeletedAt = DateTime.UtcNow;
            message.DeletedByUserId = userId;

            _unitOfWork.Repo<Message>().Update(message);
            _unitOfWork.Commit();

            _logger.LogInformation("Message {MessageId} deleted by user {UserId}", messageId, userId);
            return await Task.FromResult(true);
        }

        public async Task<bool> AddReactionAsync(int messageId, string userId, string reaction)
        {
            if (messageId <= 0)
                throw new ArgumentException("Invalid message ID", nameof(messageId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            if (string.IsNullOrWhiteSpace(reaction))
                throw new ArgumentException("Reaction is required", nameof(reaction));

            // Check if message exists and user can react to it
            var message = _unitOfWork.Repo<Message>()
                .GetAll().Where(m => m.Id == messageId && !m.IsDeleted)
                .FirstOrDefault();

            if (message == null)
                throw new KeyNotFoundException($"Message with ID {messageId} not found");

            var isMember = _unitOfWork.Repo<UserInGroup>()
                .GetAll().Where(ug => ug.GroupId == message.GroupId && ug.AppUserId == userId).FirstOrDefault();

            if (isMember is null)
                throw new UnauthorizedAccessException("You are not a member of this group");

            // Check if reaction already exists
            var existingReaction = _unitOfWork.Repo<MessageReaction>()
                .GetAll().Where(r => r.MessageId == messageId && r.UserId == userId)
                .FirstOrDefault();

            if (existingReaction != null)
            {
                // Update existing reaction
                existingReaction.Reaction = reaction;
                existingReaction.ReactedAt = DateTime.UtcNow;
                _unitOfWork.Repo<MessageReaction>().Update(existingReaction);
            }
            else
            {
                // Add new reaction
                var messageReaction = new MessageReaction
                {
                    MessageId = messageId,
                    UserId = userId,
                    Reaction = reaction,
                    ReactedAt = DateTime.UtcNow
                };
                _unitOfWork.Repo<MessageReaction>().Add(messageReaction);
            }

            _unitOfWork.Commit();

            _logger.LogInformation("User {UserId} added reaction '{Reaction}' to message {MessageId}",
                userId, reaction, messageId);

            return await Task.FromResult(true);
        }

        public async Task<bool> RemoveReactionAsync(int messageId, string userId)
        {
            if (messageId <= 0)
                throw new ArgumentException("Invalid message ID", nameof(messageId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            var reaction = _unitOfWork.Repo<MessageReaction>().GetAll().Where(r => r.MessageId == messageId && r.UserId == userId)
                .FirstOrDefault();

            if (reaction == null)
                throw new KeyNotFoundException($"Reaction not found for message {messageId} by user {userId}");

            _unitOfWork.Repo<MessageReaction>().Delete(reaction);

            _unitOfWork.Commit();

            _logger.LogInformation("User {UserId} removed reaction from message {MessageId}", userId, messageId);
            return await Task.FromResult(true);
        }

        public async Task<bool> MarkMessageAsReadAsync(int messageId, string userId)
        {
            if (messageId <= 0)
                throw new ArgumentException("Invalid message ID", nameof(messageId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            var messageDetail = _unitOfWork.Repo<MessageDetails>().GetAll().Where(md => md.MessageId == messageId && md.RecieverUserId == userId)
                .FirstOrDefault();

            if (messageDetail == null)
                throw new KeyNotFoundException($"Message detail not found for message {messageId} and user {userId}");

            if (!messageDetail.IsRead)
            {
                messageDetail.IsRead = true;
                messageDetail.ReadAt = DateTime.UtcNow;
                _unitOfWork.Repo<MessageDetails>().Update(messageDetail);
                _unitOfWork.Commit();

                _logger.LogDebug("Message {MessageId} marked as read by user {UserId}", messageId, userId);
            }

            return await Task.FromResult(true);
        }

        public async Task<List<MessageDto>> GetGroupMessagesAsync(int groupId, int page = 1, int pageSize = 50)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 50;

            var skip = (page - 1) * pageSize;

            // Use lazy loading proxies (no .Include needed)
            var messages = _unitOfWork.Repo<Message>().GetAll()
                .Where(m => m.GroupId == groupId && !m.IsDeleted)
                .OrderByDescending(m => m.DateTimeOfSendingMessage)
                .Skip(skip)
                .Take(pageSize)
                .ToList();

            var currentUserId = await GetCurrentUserIdAsync();
            var messageDtos = new List<MessageDto>();

            foreach (var message in messages)
            {
                var dto = await MapMessageToDto(message, currentUserId);

                // Add reactions using lazy loading
                if (message.Reactions != null)
                {
                    dto.Reactions = message.Reactions
                        .Select(r => new ReactionDto
                        {
                            UserId = r.UserId,
                            UserName = r.User?.UserName ?? "Unknown",
                            Reaction = r.Reaction,
                            ReactedAt = r.ReactedAt
                        })
                        .ToList();
                }

                messageDtos.Add(dto);
            }

            return messageDtos;
        }

        #endregion

        #region Group Operations

        public async Task<GroupDto> CreateGroupAsync(string name, string description, string creatorId, int? teacherId)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Group name is required", nameof(name));

            if (string.IsNullOrWhiteSpace(creatorId))
                throw new ArgumentException("Creator ID is required", nameof(creatorId));

            if (name.Length > 100)
                throw new ArgumentException("Group name cannot exceed 100 characters", nameof(name));

            if (description?.Length > 500)
                throw new ArgumentException("Description cannot exceed 500 characters", nameof(description));

            // Check if group with same name already exists
            var existingGroup = _unitOfWork.Repo<Group>()
                .GetAll().Where(g => g.GroupName == name && g.IsActive)
                .FirstOrDefault();

            if (existingGroup != null)
                throw new InvalidOperationException($"A group with name '{name}' already exists");

            // Create group
            var group = new Group
            {
                GroupName = name,
                Description = description ?? string.Empty,
                CreatedByUserId = creatorId,
                TeacherId = teacherId,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            _unitOfWork.Repo<Group>().Add(group);
            _unitOfWork.Commit();

            // Add creator as admin member
            var userInGroup = new UserInGroup
            {
                GroupId = group.Id,
                AppUserId = creatorId,
                IsAdmin = true,
                JoinedAt = DateTime.UtcNow
            };

            _unitOfWork.Repo<UserInGroup>().Add(userInGroup);
            _unitOfWork.Commit();

            _logger.LogInformation("Group {GroupName} created by user {CreatorId}", name, creatorId);

            return await GetGroupByIdAsync(group.Id);
        }

        public async Task<bool> UpdateGroupAsync(int groupId, string name, string description, string? groupImage)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Group name is required", nameof(name));

            var group = _unitOfWork.Repo<Group>()
                .GetAll().Where(g => g.Id == groupId && g.IsActive)
                .FirstOrDefault();

            if (group == null)
                throw new KeyNotFoundException($"Group with ID {groupId} not found");

            // Check if new name is already taken by another group
            if (name != group.GroupName)
            {
                var nameExists = _unitOfWork.Repo<Group>()
                    .GetAll().FirstOrDefault(g => g.GroupName == name && g.Id != groupId && g.IsActive);

                if (nameExists is not null)
                    throw new InvalidOperationException($"A group with name '{name}' already exists");
            }

            group.GroupName = name;
            group.Description = description ?? string.Empty;

            if (!string.IsNullOrWhiteSpace(groupImage))
                group.GroupImage = groupImage;

            group.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repo<Group>().Update(group);
            _unitOfWork.Commit();

            _logger.LogInformation("Group {GroupId} updated", groupId);
            return await Task.FromResult(true);
        }

        public async Task<GroupDto> GetGroupByIdAsync(int groupId)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            var group = _unitOfWork.Repo<Group>()
                .GetAll().Where(g => g.Id == groupId && g.IsActive)
                .FirstOrDefault();

            if (group == null)
                throw new KeyNotFoundException($"Group with ID {groupId} not found");

            var currentUserId = await GetCurrentUserIdAsync();
            var unreadCount = await GetUnreadMessageCountAsync(groupId, currentUserId);

            // Get last message using lazy loading
            var lastMessage = group.Messages?
                .Where(m => !m.IsDeleted)
                .OrderByDescending(m => m.DateTimeOfSendingMessage)
                .FirstOrDefault();

            return MapGroupToDto(group, unreadCount, lastMessage, currentUserId);
        }

        public async Task<List<GroupDto>> GetUserGroupsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID cannot be null or empty", nameof(userId));

            var userGroups = _unitOfWork.Repo<UserInGroup>()
                .GetAll().Where(ug => ug.AppUserId == userId && ug.Group != null && ug.Group.IsActive)
                .ToList();

            var result = new List<GroupDto>();

            foreach (var userGroup in userGroups)
            {
                if (userGroup.Group == null) continue;

                var group = userGroup.Group;
                var unreadCount = await GetUnreadMessageCountAsync(group.Id, userId);

                // Get last message using lazy loading
                var lastMessage = group.Messages?
                    .Where(m => !m.IsDeleted)
                    .OrderByDescending(m => m.DateTimeOfSendingMessage)
                    .FirstOrDefault();

                result.Add(MapGroupToDto(group, unreadCount, lastMessage, userId));
            }

            return result;
        }

        public async Task<bool> AddUserToGroupAsync(int groupId, string userId)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            // Check if group exists
            var group = _unitOfWork.Repo<Group>().GetAll().FirstOrDefault(g => g.Id == groupId && g.IsActive);

            if (group == null)
                throw new KeyNotFoundException($"Group with ID {groupId} not found");

            // Check if user exists
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
                throw new KeyNotFoundException($"User with ID {userId} not found");

            // Check if user is already a member
            var existingMembership = _unitOfWork.Repo<UserInGroup>()
                .GetAll().FirstOrDefault(ug => ug.GroupId == groupId && ug.AppUserId == userId);

            if (existingMembership != null)
                throw new InvalidOperationException($"User {userId} is already a member of group {groupId}");

            // Add user to group
            var userInGroup = new UserInGroup
            {
                GroupId = groupId,
                AppUserId = userId,
                IsAdmin = false,
                JoinedAt = DateTime.UtcNow
            };

            _unitOfWork.Repo<UserInGroup>().Add(userInGroup);
            _unitOfWork.Commit();

            _logger.LogInformation("User {UserId} added to group {GroupId}", userId, groupId);
            return await Task.FromResult(true);
        }

        public async Task<bool> RemoveUserFromGroupAsync(int groupId, string userId)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            var membership = _unitOfWork.Repo<UserInGroup>()
                .GetAll().FirstOrDefault(ug => ug.GroupId == groupId && ug.AppUserId == userId);

            if (membership == null)
                throw new KeyNotFoundException($"User {userId} is not a member of group {groupId}");

            // Check if user is trying to remove themselves
            var currentUserId = await GetCurrentUserIdAsync();
            var isSelfRemoval = userId == currentUserId;

            // If not self-removal, check if current user is admin
            if (!isSelfRemoval)
            {
                var isAdmin = await IsGroupAdminAsync(groupId, currentUserId);
                if (!isAdmin)
                    throw new UnauthorizedAccessException("Only group admins can remove other members");
            }

            _unitOfWork.Repo<UserInGroup>().Delete(membership);
            _unitOfWork.Commit();

            _logger.LogInformation("User {UserId} removed from group {GroupId}", userId, groupId);
            return await Task.FromResult(true);
        }

        public async Task<bool> UpdateMemberRoleAsync(int groupId, string userId, bool isAdmin)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            // Check if current user is admin
            var currentUserId = await GetCurrentUserIdAsync();
            var currentUserIsAdmin = await IsGroupAdminAsync(groupId, currentUserId);

            if (!currentUserIsAdmin)
                throw new UnauthorizedAccessException("Only group admins can update member roles");

            // Cannot update own role (admins cannot demote themselves)
            if (userId == currentUserId)
                throw new InvalidOperationException("Cannot update your own role");

            var membership = _unitOfWork.Repo<UserInGroup>()
                .GetAll().FirstOrDefault(ug => ug.GroupId == groupId && ug.AppUserId == userId);

            if (membership == null)
                throw new KeyNotFoundException($"User {userId} is not a member of group {groupId}");

            membership.IsAdmin = isAdmin;
            membership.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.Repo<UserInGroup>().Update(membership);
            _unitOfWork.Commit();

            _logger.LogInformation("User {UserId} role updated to {Role} in group {GroupId}",
                userId, isAdmin ? "Admin" : "Member", groupId);

            return await Task.FromResult(true);
        }


        public async Task<List<GroupMemberDto>> GetGroupMembersAsync(int groupId)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            var members = _unitOfWork.Repo<UserInGroup>()
                .GetAll().Where(ug => ug.GroupId == groupId)
                .OrderByDescending(ug => ug.IsAdmin)
                .ThenBy(ug => ug.AppUser != null ? ug.AppUser.UserName : string.Empty)
                .Select(ug => new GroupMemberDto
                {
                    UserId = ug.AppUserId,
                    UserName = ug.AppUser != null ? ug.AppUser.UserName : "Unknown",
                    Email = ug.AppUser != null ? ug.AppUser.Email : string.Empty,
                    IsAdmin = ug.IsAdmin,
                    JoinedAt = ug.JoinedAt,
                    LastSeen = ug.AppUser != null ? ug.AppUser.LastLoginDate : null
                })
                .ToList();

            return await Task.FromResult(members);
        }

        public async Task<ChatStatisticsDto> GetGroupStatisticsAsync(int groupId)
        {
            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            var group = _unitOfWork.Repo<Group>()
                .GetAll().FirstOrDefault(g => g.Id == groupId);

            if (group == null)
                throw new KeyNotFoundException($"Group with ID {groupId} not found");

            var now = DateTime.UtcNow;
            var today = now.Date;
            var weekAgo = today.AddDays(-7);
            var monthAgo = today.AddDays(-30);

            // Get statistics
            var totalMessages = _unitOfWork.Repo<Message>()
                .GetAll().Count(m => m.GroupId == groupId && !m.IsDeleted);

            var totalMembers = _unitOfWork.Repo<UserInGroup>()
                .GetAll().Count(ug => ug.GroupId == groupId);

            var messagesToday = _unitOfWork.Repo<Message>()
                .GetAll().Count(m => m.GroupId == groupId && !m.IsDeleted &&
                                m.DateTimeOfSendingMessage >= today);

            var messagesThisWeek = _unitOfWork.Repo<Message>()
               .GetAll().Count(m => m.GroupId == groupId && !m.IsDeleted &&
                                m.DateTimeOfSendingMessage >= weekAgo);

            var messagesThisMonth = _unitOfWork.Repo<Message>()
                .GetAll().Count(m => m.GroupId == groupId && !m.IsDeleted &&
                                m.DateTimeOfSendingMessage >= monthAgo);

            var activeUsers = _unitOfWork.Repo<Message>()
                .GetAll().Where(m => m.GroupId == groupId && !m.IsDeleted &&
                          m.DateTimeOfSendingMessage >= monthAgo)
                .Select(m => m.SendUserId)
                .Distinct()
                .Count();

            var lastMessageTime = await GetLastMessageTimeAsync(groupId);

            return new ChatStatisticsDto
            {
                GroupId = groupId,
                GroupName = group.GroupName,
                TotalMessages = totalMessages,
                TotalMembers = totalMembers,
                ActiveMembers = activeUsers,
                MessagesToday = messagesToday,
                MessagesThisWeek = messagesThisWeek,
                MessagesThisMonth = messagesThisMonth,
                CreatedAt = group.CreatedAt,
                LastMessageAt = lastMessageTime
            };
        }

        #endregion

        #region File Operations

        public async Task<FileUploadResult> UploadChatFileAsync(IFormFile file, string userId, int groupId)
        {
            ValidateFileUpload(file, userId, groupId);

            var isMember = _unitOfWork.Repo<UserInGroup>()
                .GetAll().FirstOrDefault(ug => ug.GroupId == groupId && ug.AppUserId == userId);

            if (isMember is null)
                return FileUploadResult.Failed("You are not a member of this group");

            var result = await _fileUploadService.UploadFileAsync(file, "chat-files");

            if (result.Success)
            {
                result.FileType = DetermineFileType(file.FileName);
            }

            return result;
        }

        public async Task<FileUploadResult> UploadVoiceRecordingAsync(IFormFile audioFile, string userId)
        {
            if (audioFile == null || audioFile.Length == 0)
                throw new ArgumentException("Audio file cannot be empty", nameof(audioFile));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            // Validate audio file type
            var validExtensions = new[] { ".mp3", ".wav", ".ogg", ".m4a", ".flac" };
            var ext = Path.GetExtension(audioFile.FileName).ToLower();

            if (!validExtensions.Contains(ext))
                throw new ArgumentException($"Invalid audio format. Supported formats: {string.Join(", ", validExtensions)}");

            // Validate file size (max 10MB for voice recordings)
            const long maxFileSize = 10 * 1024 * 1024;
            if (audioFile.Length > maxFileSize)
                throw new ArgumentException($"Audio file size exceeds maximum limit of {maxFileSize / (1024 * 1024)} MB");

            var result = await _fileUploadService.UploadFileAsync(audioFile, "voice-recordings");

            if (result.Success)
            {
                result.FileType = "Audio";
            }

            return result;
        }

        public string FormatFileSize(long fileSize)
        {
            return _fileUploadService.FormatFileSize(fileSize);
        }

        #endregion

        #region Private Methods

        private void ValidateMessageDto(MessageCreateDto messageDto)
        {
            if (messageDto == null)
                throw new ArgumentNullException(nameof(messageDto));

            if (string.IsNullOrWhiteSpace(messageDto.SenderId))
                throw new ArgumentException("Sender ID is required", nameof(messageDto.SenderId));

            // UNCOMMENT OR FIX THIS VALIDATION:
            if (string.IsNullOrWhiteSpace(messageDto.Content) &&
                string.IsNullOrWhiteSpace(messageDto.FileUrl))
                throw new ArgumentException("Message must have content or a file", nameof(messageDto.Content));

            if (messageDto.GroupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(messageDto.GroupId));
        }

        private async Task ValidateGroupMembership(int groupId, string userId)
        {
            var isMember = _unitOfWork.Repo<UserInGroup>()
                .GetAll().FirstOrDefault(ug => ug.GroupId == groupId && ug.AppUserId == userId);

            if (isMember is null)
            {
                _logger.LogWarning("User {UserId} attempted to send message to group {GroupId} without membership",
                    userId, groupId);
                throw new UnauthorizedAccessException("User is not a member of this group");
            }
        }
        private async Task<Message> CreateMessageEntity(MessageCreateDto messageDto)
        {
            var message = new Message
            {
                SendUserId = messageDto.SenderId,
                GroupId = messageDto.GroupId,
                MessageText = messageDto.Content ?? string.Empty,
                MessageType = messageDto.MessageType,
                DateTimeOfSendingMessage = DateTime.UtcNow,

                // Set defaults for deletion-related fields
                IsDeleted = false,
                DeletedByUserId = null,
                DeletedAt = null
            };

            // Only set file properties if provided
            if (!string.IsNullOrWhiteSpace(messageDto.FileUrl))
                message.FileUrl = messageDto.FileUrl;

            if (!string.IsNullOrWhiteSpace(messageDto.FileName))
                message.FileName = messageDto.FileName;

            if (!string.IsNullOrWhiteSpace(messageDto.ThumbnailUrl))
                message.ThumbnailUrl = messageDto.ThumbnailUrl;

            if (messageDto.FileSize.HasValue)
                message.FileSize = messageDto.FileSize.Value;

            return message;
        }

        private async Task CreateMessageDetailsForGroupMembers(Message message, MessageCreateDto messageDto)
        {
            var groupMemberIds = _unitOfWork.Repo<UserInGroup>()
                .GetAll().Where(ug => ug.GroupId == messageDto.GroupId && ug.AppUserId != messageDto.SenderId)
                .Select(ug => ug.AppUserId)
                .ToList();

            var messageDetails = groupMemberIds.Select(memberId => new MessageDetails
            {
                MessageId = message.Id,
                RecieverUserId = memberId,
                IsRead = false
            }).ToList();

            foreach (var item in messageDetails)
            {
                _unitOfWork.Repo<MessageDetails>().Add(item);
            }
        }
        // Replace your MapMessageToDto method in ChatService with this:

        private async Task<MessageDto> MapMessageToDto(Message message, string? currentUserId)
        {
            var sender = await _userManager.FindByIdAsync(message.SendUserId);

            return new MessageDto
            {
                Id = message.Id,
                SenderId = message.SendUserId,
                SenderName = sender?.UserName ?? "Unknown",
                SenderInitials = GetInitials(sender?.UserName),
                Content = message.MessageText,
                MessageType = message.MessageType.ToString(),
                FileUrl = message.FileUrl,
                FileName = message.FileName,
                FileSize = message.FileSize,  // ADDED
                FileSizeFormatted = FormatFileSize(message.FileSize ?? 0),
                ThumbnailUrl = message.ThumbnailUrl,  // ADDED
                SentTime = message.DateTimeOfSendingMessage,
                IsCurrentUser = currentUserId != null && message.SendUserId == currentUserId,
                IsDeleted = message.IsDeleted,
                Reactions = new List<ReactionDto>()
            };
        }
        private GroupDto MapGroupToDto(Group group, int unreadCount, Message? lastMessage, string? userId)
        {
            var lastMessageDto = lastMessage != null ?
                new LastMessageDto
                {
                    Content = lastMessage.MessageText,
                    SenderName = lastMessage.Sender?.UserName ?? "Unknown",
                    SentTime = lastMessage.DateTimeOfSendingMessage,
                    MessageType = lastMessage.MessageType.ToString()
                } : null;

            return new GroupDto
            {
                Id = group.Id,
                Name = group.GroupName,
                Description = group.Description ?? string.Empty,
                GroupImage = group.GroupImage,
                UnreadCount = unreadCount,
                MemberCount = group.Members?.Count ?? 0,
                CreatedAt = group.CreatedAt,
                LastMessage = lastMessageDto
            };
        }

        private void ValidateFileUpload(IFormFile file, string userId, int groupId)
        {
            if (file == null || file.Length == 0)
                throw new ArgumentException("File cannot be empty", nameof(file));

            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("User ID is required", nameof(userId));

            if (groupId <= 0)
                throw new ArgumentException("Invalid group ID", nameof(groupId));

            const long maxFileSize = 50 * 1024 * 1024; // 50 MB
            if (file.Length > maxFileSize)
                throw new ArgumentException($"File size exceeds maximum limit of {maxFileSize / (1024 * 1024)} MB");
        }

        private string DetermineFileType(string fileName)
        {
            var ext = Path.GetExtension(fileName).ToLower();

            var imageExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".bmp", ".webp" };
            var videoExtensions = new[] { ".mp4", ".avi", ".mov", ".wmv", ".mkv" };
            var audioExtensions = new[] { ".mp3", ".wav", ".ogg", ".m4a", ".flac" };

            if (imageExtensions.Contains(ext))
                return "Image";
            if (videoExtensions.Contains(ext))
                return "Video";
            if (audioExtensions.Contains(ext))
                return "Audio";

            return "File";
        }

        private async Task<bool> IsGroupAdminAsync(int groupId, string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return false;

            return _unitOfWork.Repo<UserInGroup>()
                .GetAll().Any(ug => ug.GroupId == groupId &&
                                  ug.AppUserId == userId &&
                                  ug.IsAdmin);
        }

        private async Task<int> GetUnreadMessageCountAsync(int groupId, string? userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                return 0;

            return _unitOfWork.Repo<MessageDetails>().GetAll().Count(md => md.RecieverUserId == userId &&
                                 !md.IsRead &&
                                 md.Message != null &&
                                 md.Message.GroupId == groupId &&
                                 !md.Message.IsDeleted);
        }

        private async Task<DateTime?> GetLastMessageTimeAsync(int groupId)
        {
            var lastMessage = _unitOfWork.Repo<Message>()
                .GetAll().Where(m => m.GroupId == groupId && !m.IsDeleted)
                .OrderByDescending(m => m.DateTimeOfSendingMessage)
                .Select(m => m.DateTimeOfSendingMessage)
                .FirstOrDefault();

            return lastMessage;
        }

        private string GetInitials(string? userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return "??";

            var parts = userName.Split(' ', StringSplitOptions.RemoveEmptyEntries);

            if (parts.Length > 1)
                return (parts[0][0].ToString() + parts[^1][0].ToString()).ToUpper();

            return userName.Length > 1 ?
                userName.Substring(0, 2).ToUpper() :
                userName.ToUpper();
        }

        private async Task<string?> GetCurrentUserIdAsync()
        {
            // In a real application, this should get the user ID from HttpContext
            // For now, implement based on your authentication system
            // Example: return _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
            return null;
        }

        #endregion

    }
}