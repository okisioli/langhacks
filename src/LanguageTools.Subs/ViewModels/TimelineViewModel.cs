using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public class TimelineViewModel : ObservableObject
{
    private readonly SegmentManagerBase segmentManager;
    private readonly IPlatformService platform;
    
    public ObservableCollection<TimelineTrackViewModel> Tracks { get; set; }
    
    public TimelineViewModel(SegmentManagerBase segmentManager,
        IPlatformService platform)
    {
        this.segmentManager = segmentManager;
        this.platform = platform;
        this.segmentManager = segmentManager;
        this.platform = platform;

        segmentManager.SegmentAdded += SegmentManager_SegmentAdded;
        segmentManager.SegmentStateChanged += SegmentManager_SegmentStateChanged;
    }

    internal void CommitSegment(TimeSpan currentTime, bool isSilence)
    {
        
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
        throw new System.NotImplementedException();
    }
}