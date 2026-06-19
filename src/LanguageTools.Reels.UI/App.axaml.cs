using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;
using LanguageTools.Core.Configuration;
using LanguageTools.Reels.Services;
using LanguageTools.Reels.UI.ViewModels;
using Microsoft.Extensions.Configuration;

namespace LanguageTools.Reels.UI;

public sealed partial class App : Application
{
    public override void Initialize() => AvaloniaXamlLoader.Load(this);

    public override void OnFrameworkInitializationCompleted()
    {
        if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
        {
            OpenAiOptions options = GetRequiredOpenAiOptions();
            string outputPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                "Reels");

            desktop.MainWindow = new MainWindow
            {
                DataContext = new DownloadsViewModel(
                    new ReelProcessingService(outputPath, options.ApiKey)),
            };
        }

        base.OnFrameworkInitializationCompleted();
    }

    private static OpenAiOptions GetRequiredOpenAiOptions()
    {
        string environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
            .AddUserSecrets<App>(optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(Environment.GetCommandLineArgs().Skip(1).ToArray())
            .Build();

        OpenAiOptions options = configuration.GetSection(OpenAiOptions.SectionName).Get<OpenAiOptions>()
            ?? new OpenAiOptions();

        if (string.IsNullOrWhiteSpace(options.ApiKey))
            throw new InvalidOperationException(
                $"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");

        return options;
    }
}
