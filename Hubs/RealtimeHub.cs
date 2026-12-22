using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Hubs;

[Authorize]
public sealed class RealtimeHub(IChatService chatService) : Hub
{
    public static string UserGroup(int userId) => $"user:{userId}";
    public static string ConversationGroup(int id) => $"conversation:{id}";

    public async Task JoinConversation(int conversationId)
    {
        var (userId, role) = Identity();
        if (!await chatService.CanAccessAsync(conversationId, userId, role, Context.ConnectionAborted)) throw new HubException("Bạn không có quyền truy cập hội thoại.");
        await Groups.AddToGroupAsync(Context.ConnectionId, ConversationGroup(conversationId), Context.ConnectionAborted);
    }

    public async Task SendMessage(int conversationId, string content)
    {
        var (userId, role) = Identity();
        await chatService.SendMessageAsync(conversationId, userId, role, content, Context.ConnectionAborted);
    }

    public override async Task OnConnectedAsync()
    {
        var (userId, role) = Identity();
        await Groups.AddToGroupAsync(Context.ConnectionId, UserGroup(userId), Context.ConnectionAborted);
        if (NhaMinh.API.Constants.RoleCodes.IsEmployee(role))
            await Groups.AddToGroupAsync(Context.ConnectionId, "employees", Context.ConnectionAborted);
        await base.OnConnectedAsync();
    }

    private (int UserId, string Role) Identity()
    {
        if (!int.TryParse(Context.User?.FindFirstValue(ClaimTypes.NameIdentifier), out var id)) throw new HubException("Token không hợp lệ.");
        return (id, Context.User?.FindFirstValue(ClaimTypes.Role) ?? string.Empty);
    }
}
