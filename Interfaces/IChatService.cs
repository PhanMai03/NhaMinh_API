using NhaMinh.API.DTOs;

namespace NhaMinh.API.Interfaces;

public interface IChatService
{
    Task<ChatConversationDto> GetOrCreateCustomerConversationAsync(int customerId, CancellationToken ct);
    Task<IReadOnlyList<ChatConversationDto>> GetConversationsAsync(int userId, string role, CancellationToken ct);
    Task<IReadOnlyList<ChatMessageDto>> GetMessagesAsync(int conversationId, int userId, string role, CancellationToken ct);
    Task<ChatMessageDto> SendMessageAsync(int conversationId, int senderId, string role, string content, CancellationToken ct);
    Task<bool> CanAccessAsync(int conversationId, int userId, string role, CancellationToken ct);
}
