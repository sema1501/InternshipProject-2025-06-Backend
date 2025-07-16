using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Models
{
    public class Coin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Symbol { get; set; } = string.Empty;

        [DataType(DataType.Currency)]
        public decimal CurrentPrice { get; set; }

        [DataType(DataType.Currency)]
        public decimal MarketCap { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public virtual ICollection<FavoriteCoin> FavoriteCoins { get; set; } = new List<FavoriteCoin>();
    }
}