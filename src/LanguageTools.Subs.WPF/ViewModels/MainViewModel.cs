using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Subs.WPF.Models;
using LanguageTools.Subs.WPF.Services;

namespace LanguageTools.Subs.WPF.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly IPlaybackService playbackService;
    private readonly Dispatcher dispatcher;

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
        Dispatcher dispatcher)
    {
        this.playbackService = playbackService;
        this.dispatcher = dispatcher;
        playbackService.TimerTick += PlaybackService_TimerTick;
        
        Segments = new ObservableCollection<Segment>();
        var random = new Random();

        /*
        for (int i = 0; i < 4; i++)
        {
            var startTime = Segments.Any() ? Segments[i-1].EndTime : TimeSpan.FromSeconds(0);
            var endTime = startTime + TimeSpan.FromSeconds(random.NextInt64(3) + 1);
            
            Segments.Add(new Segment()
            {
                StartTime = startTime,
                EndTime = endTime,
                IsSilence = i == 2,
                Percent = GetSegmentPercent(endTime) 
            });
        }
        */
    }

    public void CommitSegment(bool isSilence)
    {
        var lastSegment = Segments.LastOrDefault();
        if (lastSegment == null)
            return;

        lastSegment.IsSilence =  isSilence;

        dispatcher.Invoke(() =>
        {
            Segments.Add(new Segment
            {
                StartTime = lastSegment.EndTime,
                EndTime = lastSegment.EndTime
            });
        }, DispatcherPriority.ContextIdle);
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

        dispatcher.Invoke(() =>
        {
            lastSegment.EndTime = TimeSpan.FromMilliseconds(playbackService.PositionMs);
            lastSegment.Percent = GetSegmentPercent(lastSegment.EndTime);
        });
    }
}