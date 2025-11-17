using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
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
    private bool isPlaying;
    
    [ObservableProperty]
    private double currentProgress;
    
    [ObservableProperty]
    private Segment selectedSegment;

    public bool ShowPlayButton => IsFileLoaded && !IsPlaying;

    public void TogglePlayback()
    {
        if (IsPlaying)
            playbackService.Pause();
        else
            playbackService.Play();

        IsPlaying = !IsPlaying;
    }

    public void CommitSegment(bool isSilence)
    {
        // TODO disable too short segments
        // TODO prevent adding a segment overlapping with another
        // TODO move all of this logic to manager, keeping VM thin?
        
        var lastSegment = Segments.LastOrDefault();
        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = TimeSpan.FromMilliseconds(playbackService.PositionMs);
        double percent = TimeToPercent(endTime - startTime);
        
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
        IsPlaying = true;
        playbackService.Play();
        
        playbackService.EndReached -= PlaybackService_EndReached;
        playbackService.EndReached += PlaybackService_EndReached;
        playbackService.TimerTick -= PlaybackService_TimerTick;
        playbackService.TimerTick += PlaybackService_TimerTick;
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(SelectedSegment))
        {
            playbackService.PositionMs = SelectedSegment.StartTime.TotalMilliseconds;
            OnPropertyChanged(nameof(CurrentProgress));
        }
    }

    private void CreateLastSegment()
    {
        var startTime = Segments.LastOrDefault()?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = TimeSpan.FromMilliseconds(playbackService.DurationMs);
        
        // TODO ask if last segment should be silence
        platform.InvokeOnUI(() => Segments.Add(new Segment
        {
            StartTime = startTime,
            EndTime = endTime,
            Percent = TimeToPercent(endTime - startTime),
            IsSilence = false
        }));
    }

    private void PlaybackService_TimerTick(object sender, EventArgs e)
    {
        CurrentProgress = TimeToPercent(playbackService.PositionMs);
    }
    
    private void PlaybackService_EndReached(object sender, EventArgs e)
    {
        IsPlaying = false;
        CreateLastSegment();
        SelectedSegment = Segments.First();
    }

    double TimeToPercent(double milliseconds) => milliseconds / playbackService.DurationMs;
    
    double TimeToPercent(TimeSpan time) => TimeToPercent(time.TotalMilliseconds);
}