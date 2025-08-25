using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.ModelBinding.Binders;
using Microsoft.AspNetCore.SignalR;
using SignalRHub = Microsoft.AspNetCore.SignalR.Hub;

namespace Friend2TalkConvo.Hub.SignalRs;

[Authorize]
public class ChatHub : SignalRHub
{
    public override async Task OnConnectedAsync()
    {
        var userId = Context.User!.FindFirst("sub")!.Value;
        var convIds = await _repo.GetConversationIdsForUserAsync(Guid.Parse(userId));
        foreach (var id in convIds)
            await Groups.AddToGroupAsync(Context.ConnectionId, id.ToString());

        await Clients.Caller.SendAsync("presence", new { status = "online" });
        await base.OnConnectedAsync();
    }

    public async Task SendMessageToConversation(Guid conversationId, string message, string? clientMessageId)
    {
        var userId = Guid.Parse(Context.User!.FindFirst("sub")!.Value);

        await _authz.EnsureCanSendAsync(userId, conversationId);

        await _moderation.EnsureCleanAsync(message);

        var msg = await _repo.CreateMessageAsync(conversationId, userId, message, clientMessageId);

        // 4) receipts: mark delivered for online members in this node if you wish
        await _repo.MarkDeliveredAsync(msg.Id, deliveredUserIds: null);

        // 5) broadcast
        await Clients.Group(conversationId.ToString()).SendAsync("messageCreated", new
        {
            id = msg.Id,
            conversationId,
            senderId = userId,
            message = msg.Body,
            createdAt = msg.CreatedAt,
            clientMessageId
        });
    }

    public Task Typing(Guid conversationId, bool isTyping) =>
    Clients.OthersInGroup(conversationId.ToString()).SendAsync("typing", new { conversationId, userId = Context.User!.FindFirst("sub")!.Value, isTyping });

    public async Task AckRead(Guid conversationId, Guid messageId)
    {
        var userId = Guid.Parse(Context.User!.FindFirst("sub")!.Value);
        await _repo.MarkReadAsync(messageId, userId);
        await Clients.Group(conversationId.ToString()).SendAsync("readReceipt", new { conversationId, messageId, userId });
    }

    private readonly IChatRepository _repo;
    private readonly IAuthorizationService _authz;
    private readonly IModerationService _moderation;
    public ChatHub(IChatRepository repo, IAuthorizationService authz, IModerationService moderation)
        => (_repo, _authz, _moderation) = (repo, authz, moderation);
}