using System;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Configuration;

namespace LanguageTools.Reels;

class Program
{
    private const string OutputPath = "C:\\Users\\olive\\Reels";
    
    static async Task Main(string[] args)
    {
        OpenAiOptions openAiOptions = GetRequiredOpenAiOptions(args);

        Console.WriteLine("Enter the reel's URL:");
        string url = Console.ReadLine();
        var processingService = new ReelProcessingService(OutputPath, openAiOptions.ApiKey);
        string videoFile = await processingService.ProcessAsync(url);
        Console.WriteLine($"Video saved to '{videoFile}'.");
    }

    private static OpenAiOptions GetRequiredOpenAiOptions(string[] args)
    {
        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddEnvironmentVariables(prefix: "DEV_LANGHACKS_")
            .AddCommandLine(args)
            .Build();

        OpenAiOptions options = configuration.GetSection(OpenAiOptions.SectionName).Get<OpenAiOptions>()
            ?? new OpenAiOptions();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException($"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");

        return options;
    }
}
