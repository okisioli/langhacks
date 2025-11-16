using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.WPF.Models;
using LanguageTools.Subs.WPF.Services;

namespace LanguageTools.Subs.WPF.ViewModels;

public class MainViewModel : ObservableObject
{
    private readonly IPlaybackService playbackService;
    
    public ObservableCollection<Segment> Segments { get; private set; }
    
    public MainViewModel(IPlaybackService playbackService)
    {
        this.playbackService = playbackService;
        Segments = new ObservableCollection<Segment>();
        var random = new Random();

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
    }

    private double GetSegmentPercent(TimeSpan endTime)
    {
        double positionMs = endTime.TotalMilliseconds; 
        double durationMs = playbackService.DurationMs;
        double positionPercent = positionMs / durationMs;
        return positionPercent;
    }
}