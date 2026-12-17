using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.CLI.Configuration;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Reels;

class Program
{
    static async Task<int> Main(string[] args)
    {
        if (!CliDependencies.CheckPath())
            return 1;

        OpenAiOptions openAiOptions = CliConfiguration.ReadOpenAiOptions(args);
        if (string.IsNullOrWhiteSpace(openAiOptions.ApiKey))
        {
            Console.Error.WriteLine("Error: Missing OpenAI API key. Set the OpenAI__ApiKey environment variable and try again.");
            return 1;
        }

        string outputDirectory = Directory.GetCurrentDirectory();
        string temporaryDirectory = Path.Combine(Path.GetTempPath(), "LanguageTools.Reels.CLI");

        using var host = new HostBuilder()
            .ConfigureLogging(logging => logging.AddConsole())
            .ConfigureServices(services => services
                .AddSingleton(openAiOptions)
                .AddPrompts(LanguagePrompts.Configure, typeof(LanguagePrompts).Assembly)
                .AddSingleton<IChatService, ChatServiceOpenAI>()
                .AddSingleton<ISpeechService, SpeechServiceOpenAI>()
                .AddSingleton<AudioExtractService>()
                .AddSingleton<TranslateService>()
                .AddSingleton<LatinRewriteService>()
                .AddSingleton<ReelTranslateService>()
                .AddSingleton(provider => new ReelDownloadService(
                    outputDirectory, provider.GetRequiredService<ILoggerFactory>(), temporaryDirectory))
                .AddSingleton(provider =>
                {
                    var detectionOptions = new OpenAiOptions
                    {
                        ApiKey = openAiOptions.ApiKey,
                        ChatModel = "gpt-4.1-nano"
                    };
                    var loggerFactory = provider.GetRequiredService<ILoggerFactory>();
                    var prompts = provider.GetRequiredService<IPromptProvider>();
                    var languageDetector = new TranslateService(
                        new ChatServiceOpenAI(detectionOptions, loggerFactory), prompts, loggerFactory);

                    return new ReelProcessingService(
                        provider.GetRequiredService<AudioExtractService>(),
                        provider.GetRequiredService<ReelDownloadService>(),
                        provider.GetRequiredService<ISpeechService>(),
                        languageDetector,
                        provider.GetRequiredService<ReelTranslateService>(),
                        provider.GetRequiredService<LatinRewriteService>());
                }))
            .Build();

        Console.WriteLine("Enter the reel's URL:");
        if (Console.ReadLine() is not { } url)
            return 0;

        var processingService = host.Services.GetRequiredService<ReelProcessingService>();
        string videoFile = await processingService.ProcessAsync(url);
        Console.WriteLine($"Video saved to '{videoFile}'.");
        return 0;
    }
}
