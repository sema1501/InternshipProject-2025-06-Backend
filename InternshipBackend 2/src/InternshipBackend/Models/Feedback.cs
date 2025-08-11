namespace InternshipBackend.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int? UserId { get; set; } // Nullable for anonymous feedback
        public string? Username { get; set; }
        public string Message { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
    }
}