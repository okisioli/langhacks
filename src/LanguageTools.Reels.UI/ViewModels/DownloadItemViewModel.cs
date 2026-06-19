using System;
using System.Diagnostics;
using System.IO;
using System.Threading.Tasks;
using Avalonia.Threading;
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
    [NotifyPropertyChangedFor(nameof(StatusText))]
    [NotifyPropertyChangedFor(nameof(IsProgressIndeterminate))]
    private ReelProcessingState processingState = ReelProcessingState.Downloading;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    [NotifyPropertyChangedFor(nameof(ProgressValue))]
    [NotifyPropertyChangedFor(nameof(IsProgressIndeterminate))]
    private double? downloadPercent;

    [ObservableProperty]
    private bool isDownloading = true;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(StatusText))]
    private string? errorMessage;

    public string DisplayName => OutputPath is null ? Url : Path.GetFileName(OutputPath);

    public bool IsCompleted => OutputPath is not null;

    public double ProgressValue => DownloadPercent ?? 0;

    public bool IsProgressIndeterminate =>
        ProcessingState != ReelProcessingState.Downloading || DownloadPercent is null;

    public string StatusText => ErrorMessage is not null
        ? "Processing failed."
        : ProcessingState switch
        {
            ReelProcessingState.Downloading when DownloadPercent is { } percent =>
                $"Downloading video… {percent:0.0}%",
            ReelProcessingState.Downloading => "Starting video download…",
            ReelProcessingState.ExtractingAudio => "Extracting audio…",
            ReelProcessingState.Transcribing => "Uploading audio and waiting for transcript…",
            ReelProcessingState.Translating => "Waiting for translations…",
            ReelProcessingState.Finalizing => "Finalizing files…",
            ReelProcessingState.Completed => "Ready — double-click to open.",
            _ => string.Empty,
        };

    public async Task DownloadAsync()
    {
        ReelProcessingOperation operation = processingService.CreateOperation(Url);
        operation.ProcessingStateChanged += OnProcessingStateChanged;
        operation.DownloadProgress += OnDownloadProgress;

        try
        {
            logger.LogInformation("Processing reel {Url}", Url);
            OutputPath = await operation.RunAsync();
            logger.LogInformation("Reel saved to {OutputPath}", OutputPath);
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Failed to process reel {Url}", Url);
            ErrorMessage = exception.Message;
        }
        finally
        {
            operation.ProcessingStateChanged -= OnProcessingStateChanged;
            operation.DownloadProgress -= OnDownloadProgress;
            IsDownloading = false;
        }
    }

    private void OnProcessingStateChanged(
        object? sender,
        ReelProcessingStateChangedEventArgs eventArgs) =>
        UpdateOnUiThread(() => ProcessingState = eventArgs.State);

    private void OnDownloadProgress(object? sender, ReelDownloadStatus status) =>
        UpdateOnUiThread(() => DownloadPercent = status.Percent);

    private static void UpdateOnUiThread(Action update)
    {
        if (Dispatcher.UIThread.CheckAccess())
            update();
        else
            Dispatcher.UIThread.Post(update);
    }

    private bool CanOpen() => IsCompleted;

    [RelayCommand(CanExecute = nameof(CanOpen))]
    private void Open()
    {
        Process.Start(new ProcessStartInfo(OutputPath!) { UseShellExecute = true });
    }
}
