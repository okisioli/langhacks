namespace LanguageTools.Server.Configuration;

public sealed class TelegramOptions
{
    public const string SectionName = "Telegram";

    public string BotToken { get; init; } = string.Empty;

    public string PublicBaseUrl { get; init; } = "https://localhost:7294";
}
