namespace InternshipBackend.Models
{
    public class CreatePriceAlertDto
    {
        public string CoinId { get; set; } = string.Empty; // CoinGecko ID
        public decimal TargetPrice { get; set; }
        public string AlertType { get; set; } = string.Empty; // "ABOVE" or "BELOW"
        public string? Notes { get; set; }
    }

    public class PriceAlertResponseDto
    {
        public int Id { get; set; }
        public string CoinId { get; set; } = string.Empty; // CoinGecko ID
        public string CoinName { get; set; } = string.Empty;
        public string CoinSymbol { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal TargetPrice { get; set; }
        public string AlertType { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public bool IsTriggered { get; set; }
        public DateTime? TriggeredAt { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Notes { get; set; }
    }

    public class CoinWithPriceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Symbol { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public decimal MarketCap { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool HasActiveAlert { get; set; }
    }
}
