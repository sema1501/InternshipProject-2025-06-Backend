using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Models
{
    public sealed class CreatePriceAlertDto
    {
        [Required(ErrorMessage = "CoinId boş olamaz.")]
        public string CoinId { get; set; } = string.Empty; // CS8618 fix

        [Range(0.01, double.MaxValue, ErrorMessage = "TargetPrice pozitif olmalıdır.")]
        public decimal TargetPrice { get; set; }

        [Required(ErrorMessage = "AlertType boş olamaz.")]
        [RegularExpression("ABOVE|BELOW", ErrorMessage = "AlertType sadece 'ABOVE' veya 'BELOW' olabilir.")]
        public string AlertType { get; set; } = string.Empty; // CS8618 fix

        public string? Notes { get; set; }
    }

    public sealed class PriceAlertResponseDto
    {
        public int Id { get; set; }
        public string CoinId { get; set; } = string.Empty;   // CoinGecko ID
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

    public sealed class CoinWithPriceDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;     // CS8618 fix
        public string Symbol { get; set; } = string.Empty;   // CS8618 fix
        public decimal CurrentPrice { get; set; }
        public decimal MarketCap { get; set; }
        public DateTime UpdatedAt { get; set; }
        public bool HasActiveAlert { get; set; }
    }
}
