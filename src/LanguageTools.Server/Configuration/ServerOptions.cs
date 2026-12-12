namespace LanguageTools.Server.Configuration;

public sealed class ServerOptions
{
    public const string SectionName = "Server";
    public string PublicBaseUrl { get; init; } = string.Empty;
}
