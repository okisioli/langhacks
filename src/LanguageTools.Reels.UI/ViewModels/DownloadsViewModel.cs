using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Reels.UI.ViewModels;

public sealed partial class DownloadsViewModel(
    ReelProcessingService processingService,
    ILoggerFactory loggerFactory) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(DownloadCommand))]
    private string url = string.Empty;

    public ObservableCollection<DownloadItemViewModel> Downloads { get; } = [];

    private bool CanDownload() => !string.IsNullOrWhiteSpace(Url);

    [RelayCommand(CanExecute = nameof(CanDownload))]
    private void Download()
    {
        var item = new DownloadItemViewModel(
            Url.Trim(),
            processingService,
            loggerFactory.CreateLogger<DownloadItemViewModel>());
        Downloads.Insert(0, item);
        Url = string.Empty;
        _ = item.DownloadAsync();
    }
}
