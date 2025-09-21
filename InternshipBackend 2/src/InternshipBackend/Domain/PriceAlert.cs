namespace InternshipBackend.Domain;

public enum AlertDirection { Above = 1, Below = 2 }

public class PriceAlert
{
    public int Id { get; set; }
    public int UserId { get; set; }              // alarmı kimin kurduğunu tutmak için
    public string ProductSymbol { get; set; } = default!;
    public string ProductName { get; set; } = default!;
    public AlertDirection Direction { get; set; }
    public decimal Threshold { get; set; }
    public bool IsActive { get; set; } = true;
    public decimal? LastNotifiedPrice { get; set; }
    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? TriggeredAt { get; set; }
}
