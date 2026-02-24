using Courses.BussinessLogicLayer.Interfaces;
using Dummy.NewProject.ViewModels.DTOS;
using Dummy.NewProject.ViewModels.DTOS.Dummy.NewProject.ViewModels.DTOS;
using Microsoft.AspNetCore.Http;

namespace Courses.BusinessLogicLayer.Services.Chat
{
    public interface IChatService : IMessageService, IGroupService, IChatFileService
    {
        // Explicitly hide methods with 'new' keyword
        new Task<MessageDto> SendMessageAsync(MessageCreateDto messageDto);
        new Task<bool> DeleteMessageAsync(int messageId, string userId);
        new Task<bool> AddReactionAsync(int messageId, string userId, string reaction);
        new Task<bool> RemoveReactionAsync(int messageId, string userId);
        new Task<bool> MarkMessageAsReadAsync(int messageId, string userId);
        new Task<List<MessageDto>> GetGroupMessagesAsync(int groupId, int page = 1, int pageSize = 50);

        // Group operations
        new Task<GroupDto> CreateGroupAsync(string name, string description, string creatorId, int? teacherId);
        new Task<bool> UpdateGroupAsync(int groupId, string name, string description, string? groupImage);
        new Task<GroupDto> GetGroupByIdAsync(int groupId);
        new Task<List<GroupDto>> GetUserGroupsAsync(string userId);
        new Task<bool> AddUserToGroupAsync(int groupId, string userId);
        new Task<bool> RemoveUserFromGroupAsync(int groupId, string userId);
        new Task<bool> UpdateMemberRoleAsync(int groupId, string userId, bool isAdmin);
        new Task<List<GroupMemberDto>> GetGroupMembersAsync(int groupId);
        new Task<ChatStatisticsDto> GetGroupStatisticsAsync(int groupId);

        // File operations
        new Task<FileUploadResult> UploadChatFileAsync(IFormFile file, string userId, int groupId);
        new Task<FileUploadResult> UploadVoiceRecordingAsync(IFormFile audioFile, string userId);
        new string FormatFileSize(long fileSize);
    }
}