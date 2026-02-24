using Courses.BussinessLogicLayer.Interfaces;
using Courses.DataAccessLayer.Data.Enums;
using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace Courses.Web.Hubs
{
    public class ChatHub : Hub
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AppUser> _userManager;
        private readonly ILogger<ChatHub> _logger;

        public ChatHub(
            IUnitOfWork unitOfWork,
            UserManager<AppUser> userManager,
            ILogger<ChatHub> logger)
        {
            _unitOfWork = unitOfWork ?? throw new ArgumentNullException(nameof(unitOfWork));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public override async Task OnConnectedAsync()
        {
            try
            {
                var userId = GetCurrentUserId();

                if (!string.IsNullOrEmpty(userId))
                {
                    _logger.LogInformation("User {UserId} connecting with connection ID {ConnectionId}",
                        userId, Context.ConnectionId);

                    // Store user connection
                    var userConnectionId = new UserConnectionId
                    {
                        AppUserId = userId,
                        ConnectionId = Context.ConnectionId
                    };

                    _unitOfWork.Repo<UserConnectionId>().Add(userConnectionId);

                    // Add user to their groups
                    var userGroups = _unitOfWork.Repo<UserInGroup>()
                        .GetAll()
                        .Where(g => g.AppUserId == userId && g.Group != null && g.Group.IsActive)
                        .ToList();

                    foreach (var item in userGroups)
                    {
                        await Groups.AddToGroupAsync(Context.ConnectionId, $"group_{item.GroupId}");
                    }

                    _unitOfWork.Commit();
                }

                await base.OnConnectedAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnConnectedAsync");
                throw;
            }
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            try
            {
                var connection = _unitOfWork.Repo<UserConnectionId>()
                    .GetAll()
                    .FirstOrDefault(c => c.ConnectionId == Context.ConnectionId);

                if (connection != null)
                {
                    _unitOfWork.Repo<UserConnectionId>().Delete(connection);
                    _unitOfWork.Commit();
                }

                await base.OnDisconnectedAsync(exception);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in OnDisconnectedAsync");
                throw;
            }
        }

        /// <summary>
        /// Send message to group - broadcasts to all clients
        /// </summary>
        public async Task SendToGroup(int groupId, string message)
        {
            try
            {
                _logger.LogInformation("➡️ SendToGroup Called: groupId={GroupId}", groupId);

                // 1. Validate current user
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                {
                    _logger.LogWarning("❌ SendToGroup blocked: user not authenticated.");
                    return;
                }

                var user = await _userManager.FindByIdAsync(userId);
                var userName = user?.UserName ?? "Unknown";

                // 2. Save Message to database
                var messageToSave = new Message
                {
                    SendUserId = userId,
                    GroupId = groupId,
                    MessageText = message ?? string.Empty,
                    DateTimeOfSendingMessage = DateTime.UtcNow,
                    MessageType = MessageType.Text,
                    FileName = string.Empty,
                    FileUrl = string.Empty,
                    FileSize = 0,
                    IsDeleted = false
                };

                _unitOfWork.Repo<Message>().Add(messageToSave);
                _unitOfWork.Commit();

                _logger.LogInformation("💾 Message saved with ID {Id}", messageToSave.Id);

                // 3. Create MessageDetails for each user in group
                var groupUsers = _unitOfWork.Repo<UserInGroup>()
                    .GetAll()
                    .Where(ug => ug.GroupId == groupId && ug.AppUserId != userId)
                    .ToList();

                foreach (var u in groupUsers)
                {
                    var detail = new MessageDetails
                    {
                        MessageId = messageToSave.Id,
                        RecieverUserId = u.AppUserId,
                        IsRead = false
                    };

                    _unitOfWork.Repo<MessageDetails>().Add(detail);
                }

                _unitOfWork.Commit();

                // 4. Prepare and broadcast SignalR response to ALL clients in group
                var response = new
                {
                    MessageId = messageToSave.Id,
                    SenderId = userId,
                    SenderName = userName,
                    Content = message,
                    MessageType = "Text",
                    SentTime = messageToSave.DateTimeOfSendingMessage,
                    GroupId = groupId,
                    SenderInitials = GetUserInitials(userName),
                    IsCurrentUser = false // Will be calculated on client side
                };

                // Broadcast to ALL clients in the group
                await Clients.Group($"group_{groupId}").SendAsync("ReceiveMessage", response);

                _logger.LogInformation("📤 Broadcasted Message {Id} to group_{GroupId}", messageToSave.Id, groupId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "🔥 Error in SendToGroup");
                throw;
            }
        }

        /// <summary>
        /// Notify group members that user is typing
        /// </summary>
        public async Task Typing(int groupId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return;

                var user = await _userManager.FindByIdAsync(userId);
                var userName = user?.UserName ?? "Someone";

                // Send typing notification to ALL OTHER clients in group
                await Clients.OthersInGroup($"group_{groupId}").SendAsync("UserTyping", new
                {
                    UserId = userId,
                    UserName = userName,
                    GroupId = groupId
                });

                _logger.LogDebug("User {UserName} is typing in group {GroupId}", userName, groupId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Typing method");
            }
        }

        /// <summary>
        /// Notify group members that user stopped typing
        /// </summary>
        public async Task StopTyping(int groupId)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return;

                // Send stop typing notification to ALL OTHER clients in group
                await Clients.OthersInGroup($"group_{groupId}").SendAsync("UserStopTyping", new
                {
                    UserId = userId,
                    GroupId = groupId
                });

                _logger.LogDebug("User {UserId} stopped typing in group {GroupId}", userId, groupId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in StopTyping method");
            }
        }

        private string? GetCurrentUserId() =>
            Context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;

        private string GetUserInitials(string userName)
        {
            if (string.IsNullOrWhiteSpace(userName))
                return "??";

            var parts = userName.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length > 1)
                return $"{parts[0][0]}{parts[^1][0]}".ToUpper();

            return userName.Length >= 2
                ? userName.Substring(0, 2).ToUpper()
                : userName.ToUpper();
        }
    }
}
