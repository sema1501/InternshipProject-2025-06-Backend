using System.ComponentModel.DataAnnotations;

namespace InternshipBackend.Options;

public sealed class TelegramOptions
{
    [Required] public string BotToken { get; init; } = default!;
    [Required] public string ChatId   { get; init; } = default!;
}
