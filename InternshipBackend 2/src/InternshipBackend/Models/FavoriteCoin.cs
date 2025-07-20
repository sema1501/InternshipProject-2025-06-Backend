using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InternshipBackend.Models
{
    public class FavoriteCoin
    {
        [Key]
        public int Id { get; set; }

        // User ilişkisi
        [ForeignKey(nameof(User))]
        public int UserId { get; set; }

        public virtual User User { get; set; } = null!;

        // Coin ilişkisi
        [ForeignKey(nameof(Coin))]
        public int CoinId { get; set; }

        public virtual Coin Coin { get; set; } = null!;

        

        // Eklenme zamanı
        public DateTime AddedAt { get; set; } = DateTime.UtcNow;
    }
}
