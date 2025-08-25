using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Friend2TalkConvo.API.Modules.Messages;

namespace Friend2TalkConvo.Hub.SignalRs;

public interface IChatRepository
{
    Task<IReadOnlyList<Guid>> GetConversationIdsForUserAsync(Guid userId);
    Task<bool> IsParticipantAsync(Guid conversationId, Guid userId);
    Task<Message> CreateMessageAsync(Guid conversationId, Guid senderId, string body, string? clientMessageId);
    Task<Message> GetMessageAsync(Guid messageId);
    Task MarkDeliveredAsync(Guid messageId, IEnumerable<Guid>? deliveredUserIds);
    Task MarkReadAsync(Guid messageId, Guid userId);
}

public sealed record ModerationDecision(
    bool IsSevere,
    bool IsBorderline,
    string[] Categories,
    double Score
);

public interface IModerationService
{
    Task<ModerationDecision> CheckAsync(string text);
}
