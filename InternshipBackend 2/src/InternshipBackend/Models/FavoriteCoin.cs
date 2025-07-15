using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipBackend.Models
{
    public class FavoriteCoin
    {
        public int Id { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        [ForeignKey("Coin")]
        public int CoinId { get; set; }

        public DateTime AddedAt { get; set; } = DateTime.UtcNow;

        public virtual User User { get; set; } = null!;
        public virtual Coin Coin { get; set; } = null!;
    }
}