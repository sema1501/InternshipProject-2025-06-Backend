using System.ComponentModel.DataAnnotations;
using InternshipBackend.Models; // Eğer User burada tanımlıysa

namespace InternshipBackend.Models
{
    public class PriceAlert
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public int UserId { get; set; }

        [Required]
        [StringLength(50)]
        public string CoinId { get; set; } = string.Empty; // CoinGecko ID (bitcoin, ethereum, etc.)

        [Required]
        public decimal TargetPrice { get; set; }

        [Required]
        [StringLength(10)]
        public string AlertType { get; set; } = string.Empty; // "ABOVE" or "BELOW"

        public bool IsActive { get; set; } = true;

        public bool IsTriggered { get; set; } = false;

        public DateTime? TriggeredAt { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [StringLength(500)]
        public string? Notes { get; set; }

        // Navigation properties
        public virtual User User { get; set; } = null!;
        
        // Coin navigation property kaldırıldı çünkü artık string CoinId kullanıyoruz;
    }
}
