using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string Username { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<FavoriteCoin> FavoriteCoins { get; set; } = new List<FavoriteCoin>();
        public virtual ICollection<Log> Logs { get; set; } = new List<Log>();
        public virtual ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    }
}