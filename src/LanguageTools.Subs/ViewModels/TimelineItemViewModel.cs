using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public class TimelineItemViewModel : ObservableObject
{
    public Segment Segment { get; }

    public TimelineTrackViewModel(Segment segment)
    {
        Segment = segment;
    }
}