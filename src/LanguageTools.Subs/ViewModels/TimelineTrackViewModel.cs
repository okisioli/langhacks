using System.Collections.ObjectModel;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public class TimelineTrackViewModel
{
    public Language Language { get; init; }
    
    public ObservableCollection<TimelineItemViewModel> Items { get; init; }
}