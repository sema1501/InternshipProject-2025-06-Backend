using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Options;

public sealed class PriceAlertTelegramOptions
{
    [Required] public string BotToken { get; set; } = default!;
    [Required] public string ChatId   { get; set; } = default!;
}
