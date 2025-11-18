using System.Collections.ObjectModel;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public class TimelineTrackViewModel
{
    public Language Language { get; init; }
    
    public ObservableCollection<TimelineItemViewModel> Items { get; }

    public TimelineTrackViewModel()
    {
        Items = new ObservableCollection<TimelineItemViewModel>();
    }

    internal void NotifySegmentAdded(Segment segment)
    {
        Items.Add(new TimelineItemViewModel(segment));
    }
}