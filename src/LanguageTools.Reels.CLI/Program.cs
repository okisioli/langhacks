using System;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Reels;

class Program
{
    private const string OutputPath = "C:\\Users\\olive\\Reels";
    
    static async Task Main(string[] args)
    {
        OpenAiOptions openAiOptions = GetRequiredOpenAiOptions(args);

        using var host = new HostBuilder()
            .ConfigureServices(services => services.AddLanguagePrompts())
            .Build();

        Console.WriteLine("Enter the reel's URL:");
        string url = Console.ReadLine();
        var processingService = new ReelProcessingService(
            OutputPath, openAiOptions.ApiKey, host.Services.GetRequiredService<IPromptProvider>());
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
