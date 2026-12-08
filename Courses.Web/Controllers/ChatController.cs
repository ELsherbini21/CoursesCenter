using Courses.Business.Services;
using Courses.Web.Extensions;
using Courses.Web.Hubs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;

namespace Courses.Web.Controllers;

[Authorize]
public class ChatController(
    IChatService chatService,
    IFileStorageService fileStorage,
    IHubContext<ChatHub> hub) : AppController
{
    public async Task<IActionResult> Index(int? groupId) =>
        View(await chatService.GetPageAsync(User.GetUserId(), groupId));

    /// <summary>Saves an attachment or voice note, sends it as a message and tells the group.</summary>
    [HttpPost]
    public async Task<IActionResult> Upload(int groupId, IFormFile? file, bool isVoice)
    {
        var userId = User.GetUserId();
        // Check membership before anything is written to disk.
        if (!await chatService.IsMemberAsync(groupId, userId)) return Forbid();

        var stored = await fileStorage.SaveAsync(file, isVoice ? UploadKind.Voice : UploadKind.ChatFile);
        if (!stored.Success) return BadRequest(new { message = stored.Message });

        var sent = await chatService.SendAsync(groupId, userId, null, stored.Value);
        if (!sent.Success)
        {
            fileStorage.Delete(stored.Value!.Url);
            return BadRequest(new { message = sent.Message });
        }

        await hub.Clients.Group(ChatHub.GroupKey(groupId)).SendAsync("ReceiveMessage", sent.Value);
        return Ok();
    }
}
