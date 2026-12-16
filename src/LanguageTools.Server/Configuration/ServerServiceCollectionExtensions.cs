using System;
using System.Net.Http;
using LanguageTools.Core.Configuration;
using LanguageTools.Reels.Configuration;
using LanguageTools.Server.Services;
using LanguageTools.Server.Services.Telegram;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;

namespace LanguageTools.Server.Configuration;

internal static class ServerServiceCollectionExtensions
{
    public static void AddLanguageToolsServer(this IServiceCollection services, IConfiguration configuration)
    {
        var openAiOptions = GetRequiredOptions<OpenAiOptions>(
            configuration, OpenAiOptions.SectionName,
            options => !string.IsNullOrWhiteSpace(options.ApiKey),
            $"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");

        var telegramOptions = GetRequiredOptions<TelegramOptions>(
            configuration, TelegramOptions.SectionName,
            options => !string.IsNullOrWhiteSpace(options.BotToken),
            $"Missing required configuration value '{TelegramOptions.SectionName}:BotToken'.");

        var serverOptions = GetRequiredOptions<ServerOptions>(
            configuration, ServerOptions.SectionName,
            options => Uri.TryCreate(options.PublicBaseUrl, UriKind.Absolute, out Uri? uri)
                && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
                && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment)
                && string.IsNullOrEmpty(uri.UserInfo),
            "Server:PublicBaseUrl must be an absolute HTTP or HTTPS server base URL without query or fragment.");

        services.AddEndpointsApiExplorer();
        services.AddSwaggerGen();
        services.AddRazorPages();
        services.AddMemoryCache();
        services.AddLanguageToolsCore(openAiOptions);
        services.AddReelTranslation(Constants.GetFullPublicFolderPath());

        services.AddSingleton(telegramOptions);
        services.AddSingleton(serverOptions);
        services.AddSingleton<HttpClient>();
        services.AddSingleton<ReelSubmissionService>();
        services.AddSingleton<WebReelJobService>();
        services.AddHostedService(provider => provider.GetRequiredService<WebReelJobService>());

        services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(telegramOptions.BotToken));
        services.AddSingleton<ChatServiceFactory>();
        services.AddSingleton<TelegramWorkingMessageService>();
        services.AddSingleton<MediaDownloadService>();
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
