using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using NhaMinh.API.Constants;
using NhaMinh.API.Data;
using NhaMinh.API.DTOs;
using NhaMinh.API.Entities;
using NhaMinh.API.Hubs;
using NhaMinh.API.Interfaces;

namespace NhaMinh.API.Services;

public sealed class ChatService(AppDbContext db, IHubContext<RealtimeHub> hub) : IChatService
{
    public async Task<ChatConversationDto> GetOrCreateCustomerConversationAsync(int customerId, CancellationToken ct)
    {
        var conversation = await db.ChatConversations.FirstOrDefaultAsync(x => x.CustomerId == customerId && !x.IsClosed, ct);
        if (conversation is null)
        {
            conversation = new ChatConversation { CustomerId = customerId, CreatedDate = DateTime.UtcNow, UpdatedDate = DateTime.UtcNow };
            db.ChatConversations.Add(conversation);
            await db.SaveChangesAsync(ct);
        }
        return await MapConversationAsync(conversation, ct);
    }

    public async Task<IReadOnlyList<ChatConversationDto>> GetConversationsAsync(int userId, string role, CancellationToken ct)
    {
        var query = db.ChatConversations.AsNoTracking().Where(x => !x.IsClosed);
        if (!RoleCodes.IsEmployee(role)) query = query.Where(x => x.CustomerId == userId || x.StaffId == userId);
        var rows = await query.OrderByDescending(x => x.UpdatedDate).ToListAsync(ct);
        return await Task.WhenAll(rows.Select(x => MapConversationAsync(x, ct)));
    }

    public async Task<IReadOnlyList<ChatMessageDto>> GetMessagesAsync(int conversationId, int userId, string role, CancellationToken ct)
    {
        if (!await CanAccessAsync(conversationId, userId, role, ct)) throw new AppException("Bạn không có quyền xem hội thoại này.", 403);
        return await db.ChatMessages.AsNoTracking().Where(x => x.ConversationId == conversationId).OrderBy(x => x.SentAt)
            .Join(db.Users.AsNoTracking(), m => m.SenderId, u => u.Id, (m, u) => new ChatMessageDto(m.Id, m.ConversationId, m.SenderId, u.FullName, m.Content, m.SentAt)).ToListAsync(ct);
    }

    public async Task<ChatMessageDto> SendMessageAsync(int conversationId, int senderId, string role, string content, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(content) || content.Trim().Length > 4000) throw new AppException("Nội dung tin nhắn không hợp lệ.");
        var conversation = await db.ChatConversations.FirstOrDefaultAsync(x => x.Id == conversationId && !x.IsClosed, ct) ?? throw new AppException("Không tìm thấy hội thoại.", 404);
        if (!RoleCodes.IsEmployee(role) && conversation.CustomerId != senderId && conversation.StaffId != senderId) throw new AppException("Bạn không có quyền gửi tin nhắn.", 403);
        if (RoleCodes.IsEmployee(role) && !conversation.StaffId.HasValue) conversation.StaffId = senderId;
        var message = new ChatMessage { ConversationId = conversationId, SenderId = senderId, Content = content.Trim(), SentAt = DateTimeOffset.UtcNow };
        conversation.UpdatedDate = DateTime.UtcNow;
        db.ChatMessages.Add(message);
        await db.SaveChangesAsync(ct);
        var dto = new ChatMessageDto(message.Id, conversationId, senderId, await db.Users.Where(x => x.Id == senderId).Select(x => x.FullName).SingleAsync(ct), message.Content, message.SentAt);
        await hub.Clients.Group(RealtimeHub.ConversationGroup(conversationId)).SendAsync("ChatMessageReceived", dto, ct);
        return dto;
    }

    public Task<bool> CanAccessAsync(int conversationId, int userId, string role, CancellationToken ct) =>
        db.ChatConversations.AnyAsync(x => x.Id == conversationId && !x.IsClosed && (RoleCodes.IsEmployee(role) || x.CustomerId == userId || x.StaffId == userId), ct);

    private async Task<ChatConversationDto> MapConversationAsync(ChatConversation x, CancellationToken ct)
    {
        var names = await db.Users.AsNoTracking().Where(u => u.Id == x.CustomerId || u.Id == x.StaffId).ToDictionaryAsync(u => u.Id, u => u.FullName, ct);
        var last = await db.ChatMessages.AsNoTracking().Where(m => m.ConversationId == x.Id).OrderByDescending(m => m.SentAt).Join(db.Users.AsNoTracking(), m => m.SenderId, u => u.Id, (m, u) => new ChatMessageDto(m.Id, m.ConversationId, m.SenderId, u.FullName, m.Content, m.SentAt)).FirstOrDefaultAsync(ct);
        return new ChatConversationDto(x.Id, x.CustomerId, names.GetValueOrDefault(x.CustomerId, ""), x.StaffId, x.StaffId is int id ? names.GetValueOrDefault(id) : null, new DateTimeOffset(x.UpdatedDate, TimeSpan.Zero), last);
    }
}
