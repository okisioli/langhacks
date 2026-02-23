using System;
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using LanguageTools.Subs.Messages;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public partial class TimelineViewModel : ObservableObject,
    IRecipient<ItemSelectedMessage<SegmentViewModel>>
{
    private readonly MainViewModel mainViewModel;
    private readonly IPlaybackService playbackService;
    private readonly SegmentManagerBase segmentManager;
    private readonly IPlatformService platform;
    
    public ObservableCollection<TimelineTrackViewModel> Tracks { get; }
    
    [ObservableProperty]
    private TimeSpan currentProgress;
    
    [ObservableProperty]
    private Segment selectedSegment;

    public TimeSpan Duration => playbackService.Duration;

    public bool IsPlaying => playbackService.IsPlaying;
    
    public TimelineViewModel(IPlaybackService playbackService,
        IFileManagerService fileManagerService,
        SegmentManagerBase segmentManager,
        IPlatformService platform)
    {
        this.playbackService = playbackService;
        this.segmentManager = segmentManager;
        this.platform = platform;

        playbackService.TimerTick += PlaybackService_TimerTick;
        playbackService.IsPlayingChanged += PlaybackService_IsPlayingChanged;
        
        fileManagerService.IsFileLoadedChanged += FileManagerService_IsFileLoadedChanged;
        segmentManager.SegmentAdded += SegmentManager_SegmentAdded;
        segmentManager.SegmentStateChanged += SegmentManager_SegmentStateChanged;
        
        // TODO implement track adding / removing
        Tracks = new ObservableCollection<TimelineTrackViewModel>();
        
        WeakReferenceMessenger.Default.Register<ItemSelectedMessage<SegmentViewModel>>(this);
    }

    public void Shutdown()
    {
        playbackService.Pause();
    }

    private void LoadTimeline()
    {
        Tracks.Clear();
        // TODO set languages
        
        foreach (var track in segmentManager.LanguageTracks)
            Tracks.Add(new TimelineTrackViewModel(track, this));
    }
    
    private void FileManagerService_IsFileLoadedChanged()
    {
        OnPropertyChanged(nameof(Duration));
        LoadTimeline();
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

    private void SegmentManager_SegmentStateChanged(SegmentStateEventArgs obj)
    {
        foreach (var track in Tracks)
        {
            if (obj.IsForAllTracks || track.Language == obj.Language)
                track.NotifySegmentStateChanged(obj.Segment, obj.State);
        }
    }

    public void Receive(ItemSelectedMessage<SegmentViewModel> message)
    {
        var segment = message.Item.Segment;

        foreach (var track in Tracks)
        {
            track.SelectedItem = track.Items
                .FirstOrDefault(x => x.Segment.Index == segment.Index)!;
        }

        CurrentProgress = segment.StartTime;
    }
}