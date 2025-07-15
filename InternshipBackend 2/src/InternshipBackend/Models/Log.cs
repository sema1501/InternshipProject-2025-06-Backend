using System.ComponentModel.DataAnnotations;       // For [Required], [StringLength]
using System.ComponentModel.DataAnnotations.Schema; // For [Table], [ForeignKey]
namespace InternshipBackend.Models
{
    public class Log
    {
        public int Id { get; set; }

        [Required]
        public string Message { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string LogLevel { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        [ForeignKey("User")]
        public int? UserId { get; set; }

        public virtual User? User { get; set; }
    }
}