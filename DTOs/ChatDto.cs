using System.ComponentModel.DataAnnotations;

namespace NhaMinh.API.DTOs;

/// <summary>Payload gửi một tin nhắn trong hội thoại.</summary>
public sealed record SendChatMessageDto
{
    [Required, MaxLength(4000)]
    public required string Content { get; init; }
}

/// <summary>Tin nhắn đã lưu trong hội thoại.</summary>
public sealed record ChatMessageDto(long Id, int ConversationId, int SenderId, string SenderName, string Content, DateTimeOffset SentAt);

/// <summary>Tóm tắt một cuộc hội thoại.</summary>
public sealed record ChatConversationDto(int Id, int CustomerId, string CustomerName, int? StaffId, string? StaffName, DateTimeOffset UpdatedAt, ChatMessageDto? LastMessage);
