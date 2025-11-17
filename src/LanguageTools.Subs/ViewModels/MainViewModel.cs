using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IPlaybackService playbackService;
    private readonly SegmentManagerBase segmentManager;
    private readonly IPlatformService platform;

    public ObservableCollection<Segment> Segments { get; private set; }
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
    private bool isFileLoaded;
    
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    private bool isPlayinng;

    public bool ShowPlayButton => IsFileLoaded && !IsPlayinng;
    
    public MainViewModel(IPlaybackService playbackService,
        SegmentManagerBase segmentManager,
        IPlatformService platform)
    {
        this.playbackService = playbackService;
        this.segmentManager = segmentManager;
        this.platform = platform;
        playbackService.TimerTick += PlaybackService_TimerTick;
        
        Segments = new ObservableCollection<Segment>();
    }

    public void CommitSegment(bool isSilence)
    {
        var lastSegment = Segments.LastOrDefault();
        if (lastSegment == null)
            return;

        lastSegment.IsSilence = isSilence;
        
        // TODO add language
        if (!isSilence)
            _ = segmentManager.ProcessSegment(lastSegment, "");

        var segment = new Segment
        {
            StartTime = lastSegment.EndTime,
            EndTime = lastSegment.EndTime
        };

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

        if (!Segments.Any())
        {
            Segments.Add(new Segment());
        }

        playbackService.Play();
    }

    private double GetSegmentPercent(TimeSpan endTime)
    {
        double positionMs = endTime.TotalMilliseconds; 
        double durationMs = playbackService.DurationMs;
        double positionPercent = positionMs / durationMs;
        return positionPercent;
    }
    
    private void PlaybackService_TimerTick(object sender, EventArgs e)
    {
        var lastSegment = Segments.LastOrDefault();
        if (lastSegment == null)
            return;

        platform.InvokeOnUI(() =>
        {
            lastSegment.EndTime = TimeSpan.FromMilliseconds(playbackService.PositionMs);
            lastSegment.Percent = GetSegmentPercent(lastSegment.EndTime);
        });
    }
}