using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Models
{
    public class Coin
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(50, ErrorMessage = "Coin adı en fazla 50 karakter olabilir.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(20, ErrorMessage = "Coin sembolü en fazla 10 karakter olabilir.")]
        public string Symbol { get; set; } = string.Empty;

        
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "Fiyat negatif olamaz.")]
        public decimal CurrentPrice { get; set; }

        
        [DataType(DataType.Currency)]
        [Range(0, double.MaxValue, ErrorMessage = "Piyasa değeri negatif olamaz.")]
        public decimal MarketCap { get; set; }

        
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; } // Nullable
    

        // Favorilere eklenmiş coinler ilişkisi
        public virtual ICollection<FavoriteCoin> FavoriteCoins { get; set; } = new List<FavoriteCoin>();
    }
}
