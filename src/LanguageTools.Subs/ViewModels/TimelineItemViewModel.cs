using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public class TimelineItemViewModel(Segment segment) : ObservableObject
{
    public Segment Segment { get; } = segment;
}