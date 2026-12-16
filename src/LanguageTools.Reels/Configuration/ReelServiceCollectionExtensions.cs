using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Reels.Configuration;

public static class ReelServiceCollectionExtensions
{
    internal const string LanguageDetection = "ReelLanguageDetection";

    public static IServiceCollection AddReelTranslation(this IServiceCollection services, string outputDirectory)
    {
        return services
            .AddSingleton(provider => new ReelDownloadService(outputDirectory, provider.GetRequiredService<ILoggerFactory>()))
            .AddSingleton<ReelTranslateService>();
    }

    public static IServiceCollection AddReelProcessing(this IServiceCollection services, string outputDirectory)
    {
        return services.AddReelTranslation(outputDirectory)
            .AddKeyedSingleton<TranslateService>(LanguageDetection, (provider, _) =>
            {
                var options = new OpenAiOptions
                {
                    ApiKey = provider.GetRequiredService<OpenAiOptions>().ApiKey,
                    ChatModel = "gpt-4.1-nano"
                };
                var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                return new TranslateService(new ChatServiceOpenAI(options, loggerFactory),
                    provider.GetRequiredService<IPromptProvider>(), loggerFactory);
            })
            .AddSingleton<ReelProcessingService>();
    }
}
