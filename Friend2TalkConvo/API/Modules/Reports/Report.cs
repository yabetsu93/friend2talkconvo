namespace Friend2TalkConvo.API.Modules.Reports;
public enum StatusType { Open = 0, Reviewing = 1, Actioned = 2, Dismissed = 3 }
public class Report
{
    public Guid Id { get; set; }
    public Guid ReporterId { get; set; }
    public Guid? ReportedUserId { get; set; }
    public Guid? MessageId { get; set; }
    public string Reason { get; set; } = default!;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    // open|reviewing|actioned|dismissed
    public StatusType Status { get; set; }
}