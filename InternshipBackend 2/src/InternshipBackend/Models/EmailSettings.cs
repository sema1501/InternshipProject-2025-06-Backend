using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Models
{
    public class EmailSettings
    {
        public string From { get; set; } = string.Empty;
        public string AppPassword { get; set; } = string.Empty;
    }
}
