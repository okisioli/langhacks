using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public partial class TimelineViewModel : ObservableObject
{
    private readonly MainViewModel mainViewModel;
    private readonly IPlaybackService playbackService;
    private readonly IPlatformService platform;
    
    public ObservableCollection<TimelineTrackViewModel> Tracks { get; }
    
    [ObservableProperty]
    private TimeSpan currentProgress;

    public TimeSpan Duration => playbackService.Duration;

    public bool IsPlaying => playbackService.IsPlaying;
    
    public TimelineViewModel(IPlaybackService playbackService,
        IFileManagerService fileManagerService,
        SegmentManagerBase segmentManager,
        IPlatformService platform)
    {
        this.playbackService = playbackService;
        this.platform = platform;

        playbackService.TimerTick += PlaybackService_TimerTick;
        playbackService.IsPlayingChanged += PlaybackService_IsPlayingChanged;
        
        fileManagerService.IsFileLoadedChanged += FileManagerService_IsFileLoadedChanged;
        segmentManager.SegmentAdded += SegmentManager_SegmentAdded;
        segmentManager.SegmentStateChanged += SegmentManager_SegmentStateChanged;
        
        // TODO implement track adding / removing
        Tracks =
        [
            new TimelineTrackViewModel() { Language = Language.English },
            new TimelineTrackViewModel() { Language = Language.Czech },
            new TimelineTrackViewModel() { Language = Language.Slovak }
        ];
    }

    public void Shutdown()
    {
        playbackService.Pause();
    }

    [RelayCommand]
    private void Play(bool isFileLoaded)
    {
        if (!isFileLoaded)
            return;
        
        if (IsPlaying)
            playbackService.Pause();
        else
            playbackService.Play();
        
        OnPropertyChanged(nameof(IsPlaying));
    }
    
    private void FileManagerService_IsFileLoadedChanged()
    {
        OnPropertyChanged(nameof(Duration));
        PlayCommand.NotifyCanExecuteChanged();
    }

    private void PlaybackService_IsPlayingChanged(object sender, EventArgs e)
    {
        OnPropertyChanged(nameof(IsPlaying));
    }
    
    private void PlaybackService_TimerTick(object sender, EventArgs e)
    {
        CurrentProgress = playbackService.Position;
    }

    private void SegmentManager_SegmentAdded(Segment segment)
    {
        platform.InvokeOnUI(() =>
        {
            foreach (var item in Tracks)
                item.NotifySegmentAdded(segment);
        });
    }
    
    private void SegmentManager_SegmentStateChanged(Segment obj)
    {
        // ODO
    }
}