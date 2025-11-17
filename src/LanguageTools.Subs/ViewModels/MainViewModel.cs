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

public partial class MainViewModel : ObservableObject
{
    private readonly IPlaybackService playbackService;
    private readonly SegmentManagerBase segmentManager;
    private readonly IPlatformService platform;

    public ObservableCollection<Segment> Segments { get; private set; }
    
    public ObservableCollection<Segment> TestSegments { get; private set; }
    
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
        
        Segments = new ObservableCollection<Segment>();
        
        TestSegments = new ObservableCollection<Segment>();
        
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(0),
            EndTime = TimeSpan.FromSeconds(15),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.1,
        });
        TestSegments.Add(new Segment()
        {
            StartTime = TimeSpan.FromSeconds(15),
            EndTime = TimeSpan.FromSeconds(30),
            Percent = 0.5,
        });
    }

    public void CommitSegment(bool isSilence)
    {
        var lastSegment = Segments.LastOrDefault();

        if (lastSegment != null)
        {
            lastSegment.IsSilence = isSilence;
            _ = segmentManager.ProcessSegment(lastSegment, "");
        }

        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = TimeSpan.FromMilliseconds(playbackService.PositionMs);
        double percent = (endTime - startTime).TotalMilliseconds / playbackService.DurationMs;
        
        var segment = new Segment
        {
            StartTime = startTime,
            EndTime = endTime,
            Percent = percent
        };

        Debug.WriteLine($"VIEWMODEL add segment: {segment}");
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
    }
}