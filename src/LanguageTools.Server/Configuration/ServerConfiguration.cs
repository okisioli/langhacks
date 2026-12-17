using System;
using LanguageTools.Core.Configuration;
using Microsoft.Extensions.Configuration;

namespace LanguageTools.Server.Configuration;

internal static class ServerConfiguration
{
    internal static OpenAiOptions ReadOpenAiOptions(IConfiguration configuration)
    {
        return GetRequiredOptions<OpenAiOptions>(
            configuration, OpenAiOptions.SectionName,
            options => !string.IsNullOrWhiteSpace(options.ApiKey),
            $"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");
    }

    internal static TelegramOptions ReadTelegramOptions(IConfiguration configuration)
    {
        return GetRequiredOptions<TelegramOptions>(
            configuration, TelegramOptions.SectionName,
            options => !string.IsNullOrWhiteSpace(options.BotToken),
            $"Missing required configuration value '{TelegramOptions.SectionName}:BotToken'.");
    }

    internal static ServerOptions ReadServerOptions(IConfiguration configuration)
    {
        return GetRequiredOptions<ServerOptions>(
            configuration, ServerOptions.SectionName,
            options => Uri.TryCreate(options.PublicBaseUrl, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment)
                && string.IsNullOrEmpty(uri.UserInfo),
            "Server:PublicBaseUrl must be an absolute HTTP or HTTPS server base URL without query or fragment.");
    }

    private static TOptions GetRequiredOptions<TOptions>(
        IConfiguration configuration,
        string sectionName,
        Func<TOptions, bool> isValid,
        string errorMessage)
        where TOptions : new()
    {
        TOptions options = configuration.GetSection(sectionName).Get<TOptions>() ?? new TOptions();

        if (!isValid(options))
            throw new InvalidOperationException(errorMessage);

        return options;
    }
}
