using Courses.Business.Common;
using Courses.Business.Dtos;
using Courses.Business.Repositories;
using Courses.DataAccess;
using Courses.DataAccess.Entities;
using Courses.DataAccess.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Courses.Business.Services;

public interface IChatService
{
    Task<ChatPage> GetPageAsync(string userId, int? groupId);
    Task<List<int>> GetGroupIdsAsync(string userId);
    Task<bool> IsMemberAsync(int groupId, string userId);
    Task<Result<ChatMessage>> SendAsync(int groupId, string senderId, string? text, StoredFile? file = null);
    Task<Result<ChatMessage>> ToggleReactionAsync(int messageId, string userId, string reaction);
    Task<Result<int>> DeleteMessageAsync(int messageId, string userId);
    Task MarkGroupReadAsync(int groupId, string userId);

    // Membership is managed by the app: enrolling a student adds them to the teacher's group.
    Task EnsureTeacherGroupAsync(int teacherId);
    Task DeleteTeacherGroupAsync(int teacherId);
    Task AddToTeacherGroupAsync(int teacherId, string userId);
    Task RemoveFromTeacherGroupAsync(int teacherId, string userId);
    Task AddToAllGroupsAsync(string adminUserId);
    Task RemoveFromAllGroupsAsync(string userId);
    Task PurgeUserAsync(string userId, string newGroupOwnerId);
}

public class ChatService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager) : IChatService
{
    private const int MessagesPerPage = 100;
    private const int MaxTextLength = 2000;
    public static readonly string[] AllowedReactions = ["👍", "❤️", "😂", "😮", "👏"];

    public async Task<ChatPage> GetPageAsync(string userId, int? groupId)
    {
        var groups = await GetGroupsAsync(userId);
        var active = groups.FirstOrDefault(g => g.Id == groupId) ?? groups.FirstOrDefault();
        if (active is null)
            return new ChatPage(groups, null, [], [], false);

        await MarkGroupReadAsync(active.Id, userId);
        var members = await unitOfWork.Repo<UserInGroup>().Query()
            .Where(m => m.GroupId == active.Id)
            .OrderByDescending(m => m.IsAdmin).ThenBy(m => m.AppUser.FirstName)
            .Select(m => new ChatMember(m.AppUserId, m.AppUser.FirstName + " " + m.AppUser.LastName, m.IsAdmin))
            .ToListAsync();

        return new ChatPage(
            [.. groups.Select(g => g.Id == active.Id ? g with { UnreadCount = 0 } : g)],
            active,
            await GetMessagesAsync(active.Id),
            members,
            members.Any(m => m.UserId == userId && m.IsAdmin));
    }

    public Task<List<int>> GetGroupIdsAsync(string userId) =>
        unitOfWork.Repo<UserInGroup>().Query()
            .Where(m => m.AppUserId == userId)
            .Select(m => m.GroupId)
            .ToListAsync();

    public Task<bool> IsMemberAsync(int groupId, string userId) =>
        unitOfWork.Repo<UserInGroup>().AnyAsync(m => m.GroupId == groupId && m.AppUserId == userId);

    public async Task<Result<ChatMessage>> SendAsync(int groupId, string senderId, string? text, StoredFile? file = null)
    {
        text = text?.Trim() ?? string.Empty;
        if (text.Length == 0 && file is null)
            return Result<ChatMessage>.Fail("The message is empty.");
        if (text.Length > MaxTextLength)
            return Result<ChatMessage>.Fail($"A message can have at most {MaxTextLength} characters.");
        if (!await IsMemberAsync(groupId, senderId))
            return Result<ChatMessage>.Fail("You are not a member of this group.");

        var receiverIds = await unitOfWork.Repo<UserInGroup>().Query()
            .Where(m => m.GroupId == groupId && m.AppUserId != senderId)
            .Select(m => m.AppUserId)
            .ToListAsync();

        var message = new Message
        {
            GroupId = groupId,
            SenderId = senderId,
            Text = text,
            Type = file?.Type ?? MessageType.Text,
            FileUrl = file?.Url,
            FileName = file?.FileName,
            FileSize = file?.Size,
            Details = [.. receiverIds.Select(id => new MessageDetails { ReceiverUserId = id })]
        };
        unitOfWork.Repo<Message>().Add(message);
        await unitOfWork.SaveChangesAsync();

        return Result<ChatMessage>.Ok(await GetMessageAsync(message.Id));
    }

    public async Task<Result<ChatMessage>> ToggleReactionAsync(int messageId, string userId, string reaction)
    {
        if (!AllowedReactions.Contains(reaction))
            return Result<ChatMessage>.Fail("This reaction is not allowed.");

        var message = await unitOfWork.Repo<Message>().Query().FirstOrDefaultAsync(m => m.Id == messageId);
        if (message is null || !await IsMemberAsync(message.GroupId, userId))
            return Result<ChatMessage>.Fail("Message not found.");

        var existing = await unitOfWork.Repo<MessageReaction>().Query()
            .FirstOrDefaultAsync(r => r.MessageId == messageId && r.UserId == userId);

        if (existing is null)
            unitOfWork.Repo<MessageReaction>().Add(new MessageReaction { MessageId = messageId, UserId = userId, Reaction = reaction });
        else if (existing.Reaction == reaction)
            unitOfWork.Repo<MessageReaction>().Remove(existing);
        else
            existing.Reaction = reaction;

        await unitOfWork.SaveChangesAsync();
        return Result<ChatMessage>.Ok(await GetMessageAsync(messageId));
    }

    /// <summary>Soft delete. Returns the group id so the other members can be told.</summary>
    public async Task<Result<int>> DeleteMessageAsync(int messageId, string userId)
    {
        var message = await unitOfWork.Repo<Message>().Query().FirstOrDefaultAsync(m => m.Id == messageId);
        if (message is null || !await IsMemberAsync(message.GroupId, userId))
            return Result<int>.Fail("Message not found.");

        var isGroupAdmin = await unitOfWork.Repo<UserInGroup>()
            .AnyAsync(m => m.GroupId == message.GroupId && m.AppUserId == userId && m.IsAdmin);
        if (message.SenderId != userId && !isGroupAdmin)
            return Result<int>.Fail("You cannot delete this message.");

        message.IsDeleted = true;
        message.DeletedAt = DateTime.UtcNow;
        message.DeletedByUserId = userId;
        await unitOfWork.SaveChangesAsync();
        return Result<int>.Ok(message.GroupId);
    }

    public Task MarkGroupReadAsync(int groupId, string userId) =>
        unitOfWork.Repo<MessageDetails>().Query()
            .Where(d => d.ReceiverUserId == userId && !d.IsRead && d.Message.GroupId == groupId)
            .ExecuteUpdateAsync(update => update
                .SetProperty(d => d.IsRead, true)
                .SetProperty(d => d.ReadAt, DateTime.UtcNow));

    public async Task EnsureTeacherGroupAsync(int teacherId)
    {
        if (await unitOfWork.Repo<Group>().AnyAsync(g => g.TeacherId == teacherId)) return;

        var teacher = await unitOfWork.Repo<Teacher>().Query()
            .Where(t => t.Id == teacherId)
            .Select(t => new { t.AppUserId, t.AppUser.FirstName, CourseName = t.Course.Name })
            .FirstAsync();
        var admins = await userManager.GetUsersInRoleAsync(AppRoles.Admin);

        unitOfWork.Repo<Group>().Add(new Group
        {
            Name = $"{teacher.CourseName} - {teacher.FirstName}",
            Description = $"Chat group for {teacher.CourseName}",
            TeacherId = teacherId,
            CreatedByUserId = admins.FirstOrDefault()?.Id ?? teacher.AppUserId,
            Members =
            [
                new UserInGroup { AppUserId = teacher.AppUserId, IsAdmin = true },
                .. admins.Where(a => a.Id != teacher.AppUserId).Select(a => new UserInGroup { AppUserId = a.Id, IsAdmin = true })
            ]
        });
        await unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteTeacherGroupAsync(int teacherId)
    {
        // Members, messages, receipts and reactions are removed by the database cascade.
        var groups = await unitOfWork.Repo<Group>().Query().Where(g => g.TeacherId == teacherId).ToListAsync();
        unitOfWork.Repo<Group>().RemoveRange(groups);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task AddToTeacherGroupAsync(int teacherId, string userId)
    {
        await EnsureTeacherGroupAsync(teacherId);
        var groupId = await unitOfWork.Repo<Group>().Query()
            .Where(g => g.TeacherId == teacherId).Select(g => g.Id).FirstAsync();

        if (await IsMemberAsync(groupId, userId)) return;
        unitOfWork.Repo<UserInGroup>().Add(new UserInGroup { GroupId = groupId, AppUserId = userId });
        await unitOfWork.SaveChangesAsync();
    }

    public async Task RemoveFromTeacherGroupAsync(int teacherId, string userId)
    {
        var memberships = await unitOfWork.Repo<UserInGroup>().Query()
            .Where(m => m.Group.TeacherId == teacherId && m.AppUserId == userId)
            .ToListAsync();
        unitOfWork.Repo<UserInGroup>().RemoveRange(memberships);
        await unitOfWork.SaveChangesAsync();
    }

    public async Task AddToAllGroupsAsync(string adminUserId)
    {
        var missingGroupIds = await unitOfWork.Repo<Group>().Query()
            .Where(g => g.Members.All(m => m.AppUserId != adminUserId))
            .Select(g => g.Id)
            .ToListAsync();
        unitOfWork.Repo<UserInGroup>().AddRange(
            missingGroupIds.Select(id => new UserInGroup { GroupId = id, AppUserId = adminUserId, IsAdmin = true }));
        await unitOfWork.SaveChangesAsync();
    }

    public Task RemoveFromAllGroupsAsync(string userId) =>
        unitOfWork.Repo<UserInGroup>().Query().Where(m => m.AppUserId == userId).ExecuteDeleteAsync();

    /// <summary>Removes everything in chat that points to a user, so the user can be deleted.</summary>
    public async Task PurgeUserAsync(string userId, string newGroupOwnerId)
    {
        await unitOfWork.Repo<MessageReaction>().Query().IgnoreQueryFilters()
            .Where(r => r.UserId == userId).ExecuteDeleteAsync();
        await unitOfWork.Repo<MessageDetails>().Query().IgnoreQueryFilters()
            .Where(d => d.ReceiverUserId == userId).ExecuteDeleteAsync();
        await unitOfWork.Repo<Message>().Query().IgnoreQueryFilters()
            .Where(m => m.SenderId == userId).ExecuteDeleteAsync();
        await unitOfWork.Repo<Message>().Query().IgnoreQueryFilters()
            .Where(m => m.DeletedByUserId == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(m => m.DeletedByUserId, (string?)null));
        await unitOfWork.Repo<Group>().Query()
            .Where(g => g.CreatedByUserId == userId)
            .ExecuteUpdateAsync(update => update.SetProperty(g => g.CreatedByUserId, newGroupOwnerId));
        await RemoveFromAllGroupsAsync(userId);
    }

    private async Task<List<ChatGroupItem>> GetGroupsAsync(string userId)
    {
        var groups = await unitOfWork.Repo<UserInGroup>().Query()
            .Where(m => m.AppUserId == userId)
            .Select(m => new
            {
                m.Group.Id,
                m.Group.Name,
                Last = m.Group.Messages.OrderByDescending(x => x.SentAt)
                    .Select(x => new { x.Text, x.Type, x.SentAt })
                    .FirstOrDefault(),
                Unread = m.Group.Messages.SelectMany(x => x.Details)
                    .Count(d => d.ReceiverUserId == userId && !d.IsRead)
            })
            .ToListAsync();

        return [.. groups
            .OrderByDescending(g => g.Last?.SentAt)
            .Select(g => new ChatGroupItem(g.Id, g.Name, Preview(g.Last?.Text, g.Last?.Type), g.Last?.SentAt, g.Unread))];
    }

    private static string Preview(string? text, MessageType? type)
    {
        if (type is null) return "No messages yet";
        if (string.IsNullOrEmpty(text)) return type == MessageType.Voice ? "Voice note" : "Attachment";
        return text.Length > 30 ? text[..30] + "..." : text;
    }

    private IQueryable<Message> MessagesWithDetails() =>
        unitOfWork.Repo<Message>().Query().AsNoTracking()
            .Include(m => m.Sender)
            .Include(m => m.Reactions);

    private async Task<List<ChatMessage>> GetMessagesAsync(int groupId)
    {
        var latest = await MessagesWithDetails()
            .Where(m => m.GroupId == groupId)
            .OrderByDescending(m => m.SentAt)
            .Take(MessagesPerPage)
            .ToListAsync();

        return [.. latest.OrderBy(m => m.SentAt).Select(ToDto)];
    }

    private async Task<ChatMessage> GetMessageAsync(int messageId) =>
        ToDto(await MessagesWithDetails().FirstAsync(m => m.Id == messageId));

    private static ChatMessage ToDto(Message m) => new(
        m.Id, m.GroupId, m.SenderId, m.Sender.FullName, m.Text, m.Type.ToString(),
        m.FileUrl, m.FileName, m.FileSize, m.SentAt,
        [.. m.Reactions.GroupBy(r => r.Reaction)
            .Select(g => new ReactionSummary(g.Key, g.Count(), [.. g.Select(r => r.UserId)]))]);
}
