namespace Friend2TalkConvo.API.Modules.Messages;

public class MessageReceipt
{
    public Guid MessageId { get; set; }
    public Message Message { get; set; }
    public Guid UserId { get; set; }
    public AppUser User { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
}