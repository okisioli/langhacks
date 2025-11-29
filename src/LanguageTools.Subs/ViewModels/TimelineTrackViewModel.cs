using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public class TimelineTrackViewModel(TimelineViewModel timeline)
{
    private readonly ObservableCollection<TimelineItemViewModel> items = new();
    
    public Language Language { get; init; }
    
    public INotifyCollectionChanged Items => items;
    
    public TimeSpan Duration => timeline.Duration;

    internal void NotifySegmentAdded(Segment segment)
    {
        items.Add(new TimelineItemViewModel(segment));
    }
}