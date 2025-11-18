using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public class TimelineViewModel : ObservableObject
{
    private readonly IPlatformService platform;
    
    public ObservableCollection<TimelineTrackViewModel> Tracks { get; }
    
    public TimelineViewModel(SegmentManagerBase segmentManager,
        IPlatformService platform)
    {
        this.platform = platform;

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