using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Reels.UI.ViewModels;

public sealed partial class DownloadItemViewModel(
    string url,
    ReelProcessingService processingService,
    ILogger<DownloadItemViewModel> logger) : ObservableObject
{
    public string Url { get; } = url;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(DisplayName))]
    [NotifyPropertyChangedFor(nameof(IsCompleted))]
    [NotifyCanExecuteChangedFor(nameof(OpenCommand))]
    private string? outputPath;

    [ObservableProperty]
    private bool isDownloading = true;

    [ObservableProperty]
    private string? errorMessage;

    public string DisplayName => OutputPath is null ? Url : Path.GetFileName(OutputPath);

    public bool IsCompleted => OutputPath is not null;

    public async Task DownloadAsync()
    {
        try
        {
            logger.LogInformation("Processing reel {Url}", Url);
            OutputPath = await processingService.ProcessAsync(Url);
            logger.LogInformation("Reel saved to {OutputPath}", OutputPath);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to process reel {Url}", Url);
            ErrorMessage = exception.Message;
        }
        finally
        {
            IsDownloading = false;
        }
    }

    private bool CanOpen() => IsCompleted;

    [RelayCommand(CanExecute = nameof(CanOpen))]
    private void Open()
    {
        Process.Start(new ProcessStartInfo(OutputPath!) { UseShellExecute = true });
    }
}
