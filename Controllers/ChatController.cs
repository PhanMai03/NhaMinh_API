using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaMinh.API.Constants;
using NhaMinh.API.DTOs;
using NhaMinh.API.Interfaces;
using NhaMinh.API.Services;

namespace NhaMinh.API.Controllers;

/// <summary>API hội thoại hỗ trợ 1–1 giữa khách hàng và nhân viên.</summary>
[ApiController, Authorize, Route("api/chat")]
public sealed class ChatController(IChatService service) : ControllerBase
{
    [HttpPost("conversation")]
    [HttpPost("conversations")]
    public async Task<ActionResult<ChatConversationDto>> Conversation(CancellationToken ct)
    {
        var id = UserId();
        return Ok(await service.GetOrCreateCustomerConversationAsync(id, ct));
    }

    [HttpGet("conversations")]
    [HttpGet("conversation")]
    public async Task<ActionResult<IReadOnlyList<ChatConversationDto>>> Conversations(CancellationToken ct)
        => Ok(await service.GetConversationsAsync(UserId(), Role(), ct));

    [HttpGet("conversations/{id:int}/messages")]
    [HttpGet("conversation/{id:int}/messages")]
    public async Task<ActionResult<IReadOnlyList<ChatMessageDto>>> Messages(int id, CancellationToken ct)
        => Ok(await service.GetMessagesAsync(id, UserId(), Role(), ct));

    [HttpPost("conversations/{id:int}/messages")]
    [HttpPost("conversation/{id:int}/messages")]
    public async Task<ActionResult<ChatMessageDto>> Send(int id, SendChatMessageDto request, CancellationToken ct)
        => Ok(await service.SendMessageAsync(id, UserId(), Role(), request.Content, ct));

    private int UserId() => int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : throw new AppException("Token không hợp lệ.", 401);
    private string Role() => User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;
}
