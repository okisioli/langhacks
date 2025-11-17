using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public partial class MainViewModel(
    IPlaybackService playbackService,
    SegmentManagerBase segmentManager,
    IPlatformService platform)
    : ObservableObject
{
    #if DEBUG
    public MainViewModel() : this(null, null, null)
    {
        // for XAML preview
    }
    #endif
    
    public ObservableCollection<Segment> Segments { get; private set; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
    private bool isFileLoaded;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    private bool isPlayinng;
    
    [ObservableProperty]
    private double currentProgress;

    public bool ShowPlayButton => IsFileLoaded && !IsPlayinng;

    public void CommitSegment(bool isSilence)
    {
        var lastSegment = Segments.LastOrDefault();
        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = TimeSpan.FromMilliseconds(playbackService.PositionMs);
        double percent = (endTime - startTime).TotalMilliseconds / playbackService.DurationMs;
        
        var segment = new Segment
        {
            StartTime = startTime,
            EndTime = endTime,
            Percent = percent,
            IsSilence = isSilence,
        };

        Debug.WriteLine($"VIEWMODEL add segment: {segment}");

        _ = segmentManager.ProcessSegment(segment, "");
        platform.InvokeOnUI(() => Segments.Add(segment));
    }

    public void Shutdown()
    {
        playbackService.Pause();
    }

    [RelayCommand]
    private void OpenFile()
    {
        IsFileLoaded = true;
    }

    [RelayCommand(CanExecute = nameof(IsFileLoaded))]
    private void Play()
    {
        IsPlayinng = true;
        playbackService.Play();
        playbackService.TimerTick -= PlaybackService_TimerTick;
        playbackService.TimerTick += PlaybackService_TimerTick;
    }

    private void PlaybackService_TimerTick(object sender, EventArgs e)
    {
        CurrentProgress = playbackService.PositionMs / playbackService.DurationMs;
    }
}