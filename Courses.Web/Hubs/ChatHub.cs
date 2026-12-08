using Courses.Business.Services;
using Courses.Web.Extensions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Courses.Web.Hubs;

/// <summary>Real-time chat. It only passes calls to ChatService, which checks every permission.</summary>
[Authorize]
public class ChatHub(IChatService chatService) : Hub
{
    public static string GroupKey(int groupId) => $"group_{groupId}";

    private string UserId => Context.User!.GetUserId();

    public override async Task OnConnectedAsync()
    {
        foreach (var groupId in await chatService.GetGroupIdsAsync(UserId))
            await Groups.AddToGroupAsync(Context.ConnectionId, GroupKey(groupId));

        await base.OnConnectedAsync();
    }

    public async Task SendMessage(int groupId, string text)
    {
        var result = await chatService.SendAsync(groupId, UserId, text);
        if (result.Success)
            await Clients.Group(GroupKey(groupId)).SendAsync("ReceiveMessage", result.Value);
        else
            await Clients.Caller.SendAsync("ChatError", result.Message);
    }

    public async Task React(int messageId, string reaction)
    {
        var result = await chatService.ToggleReactionAsync(messageId, UserId, reaction);
        if (result.Success)
            await Clients.Group(GroupKey(result.Value!.GroupId)).SendAsync("MessageUpdated", result.Value);
        else
            await Clients.Caller.SendAsync("ChatError", result.Message);
    }

    public async Task DeleteMessage(int messageId)
    {
        var result = await chatService.DeleteMessageAsync(messageId, UserId);
        if (result.Success)
            await Clients.Group(GroupKey(result.Value)).SendAsync("MessageDeleted", messageId);
        else
            await Clients.Caller.SendAsync("ChatError", result.Message);
    }

    public async Task MarkRead(int groupId) => await chatService.MarkGroupReadAsync(groupId, UserId);

    public async Task Typing(int groupId, bool isTyping)
    {
        if (!await chatService.IsMemberAsync(groupId, UserId)) return;

        await Clients.OthersInGroup(GroupKey(groupId))
            .SendAsync("UserTyping", new { groupId, userName = Context.User!.Identity!.Name, isTyping });
    }
}
