using System;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Configuration;

namespace LanguageTools.Reels;

class Program
{
    private static string OutputPath = "C:\\Users\\olive\\Reels"; 
    private static string PrimarySubtitlesSuffix = "00";
    
    internal static string ApiKey { get; private set; }
    
    static async Task Main(string[] args)
    {
        OpenAiOptions openAiOptions = GetRequiredOpenAiOptions(args);
        ApiKey = openAiOptions.ApiKey;

        Console.WriteLine("Enter the reel's URL:");
        string url = Console.ReadLine();

        var mediaService = new AudioExtractService();
        var localMediaService = new ReelDownloadService(OutputPath);

        localMediaService.DownloadProgress += status =>
            Console.WriteLine("Download progress: " + status.Percent);

        string videoFile = await localMediaService.DownloadVideo(url);
        string audioFile = await mediaService.ExtractAudio(videoFile);

        Console.WriteLine();
        Console.WriteLine("Sending audio to OpenAI...");
        
        var transcriber = new SpeechServiceOpenAI(ApiKey);
        transcriber.Timestamps = true;
        string transcript = await transcriber.TranscribeFile(audioFile);

        var chatService = new ChatServiceOpenAI(ApiKey);
        var translateService = new TranslateService(chatService);
        var reelTranslator = new ReelTranslateService(translateService);

        await Task.WhenAll
        (
            Task.Run(async () =>
            {
                Console.WriteLine("Starting language detection...");
                string detectedLanguage = await translateService.DetectLanguage(transcript);
                Console.WriteLine($"Detected language is: {detectedLanguage}");
                await localMediaService.SaveSubtitles(videoFile, detectedLanguage, transcript);
                Console.WriteLine("Original subtitles saved.");
                
                var rewriteService = new LatinRewriteService();
                if (rewriteService.CanRewrite(detectedLanguage))
                {
                    string rewritten = await rewriteService.RewriteInLatin(transcript, detectedLanguage);
                    await localMediaService.SaveSubtitles(videoFile, PrimarySubtitlesSuffix, rewritten);
                    Console.WriteLine("Original subtitles in Latin saved.");
                }
            }),
            Task.Run(async () =>
            {
                Console.WriteLine("Starting English translation...");
                string english = await reelTranslator.TranslateReel(transcript, "English");
                await localMediaService.SaveSubtitles(videoFile, "en", english);
                Console.WriteLine("English subtitles saved.");
            }),
            Task.Run(async () =>
            {
                Console.WriteLine("Starting Czech translation...");
                string english = await reelTranslator.TranslateReel(transcript, "Czech");
                await localMediaService.SaveSubtitles(videoFile, "cz", english);
                Console.WriteLine("Czech subtitles saved.");
            })
        );
        
        localMediaService.Finalize(videoFile);
        Console.WriteLine("Video saved.");
    }

    private static OpenAiOptions GetRequiredOpenAiOptions(string[] args)
    {
        string environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        OpenAiOptions options = configuration.GetSection(OpenAiOptions.SectionName).Get<OpenAiOptions>()
            ?? new OpenAiOptions();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException($"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");

        return options;
    }
}
