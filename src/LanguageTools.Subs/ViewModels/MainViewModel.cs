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
    [NotifyPropertyChangedFor(nameof(Duration))]
    [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
    private bool isFileLoaded;

    [ObservableProperty]
    private TimeSpan duration;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    private bool isPlaying;
    
    [ObservableProperty]
    private TimeSpan currentProgress;
    
    [ObservableProperty]
    private Segment selectedSegment;

    public bool ShowPlayButton => IsFileLoaded && !IsPlaying;

    public void CommitSegment(bool isSilence)
    {
        // TODO disable too short segments
        // TODO prevent adding a segment overlapping with another
        // TODO move all of this logic to manager, keeping VM thin?
        
        var lastSegment = Segments.LastOrDefault();
        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = playbackService.Position;
        
        var segment = new Segment
        {
            StartTime = startTime,
            EndTime = endTime,
            IsSilence = isSilence,
        };

        Debug.WriteLine($"VIEWMODEL add segment: {segment}");

        _ = segmentManager.ProcessSegment(segment, "");
        platform.InvokeOnUI(() => Segments.Add(segment));
    }
    
    public void RetrySegment(Segment segment)
    {
        // TODO add language
        _ = segmentManager.ProcessSegment(segment, "");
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
        if (!IsFileLoaded)
            return;
        
        if (IsPlaying)
            playbackService.Pause();
        else
            playbackService.Play();
        
        IsPlaying = !IsPlaying;
        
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
            playbackService.Position = SelectedSegment.StartTime;
            CurrentProgress = playbackService.Position;
        }

        if (e.PropertyName == nameof(IsFileLoaded))
        {
            Duration = playbackService.Duration;
        }
    }

    private void PlaybackService_TimerTick(object sender, EventArgs e)
    {
        CurrentProgress = playbackService.Position;
    }
    
    private void PlaybackService_EndReached(object sender, EventArgs e)
    {
        IsPlaying = false;
        // TODO ask if last segment should be silence
        CommitSegment(false);
        SelectedSegment = Segments.First();
    }
}