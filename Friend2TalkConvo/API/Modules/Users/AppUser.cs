namespace Friend2TalkConvo.API.Modules.Users;

public class AppUser
{
    public Guid Id { get; set; }
    public string UserName { get; set; } = default;
    public string DisplayName { get; set; } = default;
    public string? Bio { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public ICollection<UserInterests> Interests { get; set; } = new List<UserInterests>();
}