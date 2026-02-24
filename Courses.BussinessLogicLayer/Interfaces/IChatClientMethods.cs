using Courses.DataAccessLayer.Models;
using Courses.DataAccessLayer.Models.ChatModels;
using Dummy.NewProject.ViewModels.DTOS;
using Dummy.NewProject.ViewModels.DTOS.Dummy.NewProject.ViewModels.DTOS;
using Microsoft.AspNetCore.Http;

namespace Courses.BussinessLogicLayer.Interfaces
{
    public interface IChatClientMethods
    {
        // here the event that all will listen at it .
        Task ReceiveMessage(string senderUser, string message);
    }

    public interface IChatFileService 
    {
        Task<FileUploadResult> UploadChatFileAsync(IFormFile file, string userId, int groupId);
        Task<FileUploadResult> UploadVoiceRecordingAsync(IFormFile audioFile, string userId);
        string FormatFileSize(long fileSize);
    }
    public interface IGroupService
    {
        Task<GroupDto> CreateGroupAsync(string name, string description, string creatorId, int? teacherId);
        Task<bool> UpdateGroupAsync(int groupId, string name, string description, string groupImage);
        Task<GroupDto> GetGroupByIdAsync(int groupId);
        Task<List<GroupDto>> GetUserGroupsAsync(string userId);
        Task<bool> AddUserToGroupAsync(int groupId, string userId);
        Task<bool> RemoveUserFromGroupAsync(int groupId, string userId);
        Task<bool> UpdateMemberRoleAsync(int groupId, string userId, bool isAdmin);
        Task<List<GroupMemberDto>> GetGroupMembersAsync(int groupId);
        Task<ChatStatisticsDto> GetGroupStatisticsAsync(int groupId);
    }
    public interface IMessageService
    {
        Task<MessageDto> SendMessageAsync(MessageCreateDto messageDto);
        Task<bool> DeleteMessageAsync(int messageId, string userId);
        Task<bool> AddReactionAsync(int messageId, string userId, string reaction);
        Task<bool> RemoveReactionAsync(int messageId, string userId);
        Task<bool> MarkMessageAsReadAsync(int messageId, string userId);
        Task<List<MessageDto>> GetGroupMessagesAsync(int groupId, int page = 1, int pageSize = 50);
    }
    


}

