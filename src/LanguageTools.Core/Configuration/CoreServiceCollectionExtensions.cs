using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageTools.Core.Configuration;

public static class CoreServiceCollectionExtensions
{
    public static IServiceCollection AddLanguageToolsCore(this IServiceCollection services, OpenAiOptions options)
    {
        return services
            .AddSingleton(options)
            .AddLanguagePrompts()
            .AddSingleton<AudioExtractService>()
            .AddSingleton<LatinRewriteService>()
            .AddSingleton<IChatService, ChatServiceOpenAI>()
            .AddSingleton<ISpeechService, SpeechServiceOpenAI>()
            .AddSingleton<TranslateService>();
    }
}
