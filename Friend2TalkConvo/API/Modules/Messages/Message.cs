using System;
namespace Friend2TalkConvo.API.Modules.Messages;

public class Message
{
    public Guid Id { get; set; }
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = default!;
    public Guid SenderId { get; set; }
    public AppUser Sender { get; set; } = default!;
    public string Body { get; set; } = default!;
    public string? MediaUrl { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? EditedAt { get; set; }
    public DateTime? DeletedAt { get; set; }
    public ICollection<MessageReceipt> Receipts { get; set; } = new List<MessageReceipt>();
    public string? ClientMessageId { get; set; }
}