namespace Friend2TalkConvo.API.Modules.Interests;

public class UserInterest
{
    public Guid UserId { get; set; }
    public AppUser User { get; set; }
    public int InteresId { get; set; }
    public Interests Interest { get; set; }
}