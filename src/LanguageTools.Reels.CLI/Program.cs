using System;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Reels.Configuration;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Reels;

class Program
{
    private const string OutputPath = "C:\\Users\\olive\\Reels";
    
    static async Task Main(string[] args)
    {
        OpenAiOptions openAiOptions = GetRequiredOpenAiOptions(args);

        using var host = new HostBuilder()
            .ConfigureLogging(logging => logging.AddConsole())
            .ConfigureServices(services => services
                .AddLanguageToolsCore(openAiOptions)
                .AddReelProcessing(OutputPath))
            .Build();

        Console.WriteLine("Enter the reel's URL:");
        if (Console.ReadLine() is not { } url)
            return;

        var processingService = host.Services.GetRequiredService<ReelProcessingService>();
        string videoFile = await processingService.ProcessAsync(url);
        Console.WriteLine($"Video saved to '{videoFile}'.");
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
