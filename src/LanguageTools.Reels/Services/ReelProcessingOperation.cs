using System;
using System.Threading;
using System.Threading.Tasks;

namespace LanguageTools.Reels.Services;

public sealed class ReelProcessingOperation
{
    private readonly ReelProcessingService processingService;
    private int hasStarted;

    internal ReelProcessingOperation(string url, ReelProcessingService processingService)
    {
        Url = url;
        this.processingService = processingService;
    }

    public string Url { get; }

    public event EventHandler<ReelProcessingStateChangedEventArgs>? ProcessingStateChanged;
    public event EventHandler<ReelDownloadStatus>? DownloadProgress;

    public Task<string> RunAsync()
    {
        if (Interlocked.Exchange(ref hasStarted, 1) != 0)
            throw new InvalidOperationException("A reel processing operation can only run once.");

        return processingService.ProcessAsync(this);
    }

    internal void ReportState(ReelProcessingState state) =>
        ProcessingStateChanged?.Invoke(this, new ReelProcessingStateChangedEventArgs(state));

    internal void ReportDownloadProgress(ReelDownloadStatus status) =>
        DownloadProgress?.Invoke(this, status);
}
