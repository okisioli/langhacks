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
        segmentManager.SegmentStateChanged += SegmentManagerOnSegmentStateChanged;
    }

    private void SegmentManager_SegmentAdded(Segment segment)
    {
        platform.InvokeOnUI(() =>
        {
            foreach (var item in Tracks)
                item.NotifySegmentAdded(segment);
        });
    }
    
    private void SegmentManagerOnSegmentStateChanged(Segment obj)
    {
        throw new System.NotImplementedException();
    }
}