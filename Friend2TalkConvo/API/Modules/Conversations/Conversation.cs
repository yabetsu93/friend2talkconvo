using Friend2TalkConvo.API.Modules.Users;

namespace Friend2TalkConvo.API.Modules.Conversations;

public enum ConversationType { Direct = 0, Group = 1, Channel = 2 }
public enum ParticipantRole { Member = 0, Admin = 1, Owner = 2 }
public class Conversation
{
    public Guid Id { get; set; }
    public ConversationType Type { get; set; }
    public string? Name { get; set; }
    public string? Topic { get; set; }
    public bool IsPrivate { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<ConversationParticipant> Participants { get; set; } = new List<ConversationParticipant>();
}

public class ConversationParticipant
{
    public Guid ConversationId { get; set; }
    public Conversation Conversation { get; set; } = default!;
    public Guid UserId { get; set; }
    public AppUser User { get; set; } = default!;
    public ParticipantRole Role { get; set; } = ParticipantRole.Member;
    public DateTime JoinedAt { get; set; } = DateTime.UtcNow;
}

