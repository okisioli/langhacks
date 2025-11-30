using CommunityToolkit.Mvvm.ComponentModel;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public partial class SegmentViewModel(Segment segment) : ObservableObject
{
    [ObservableProperty]
    private SegmentState state;
    
    public Segment Segment { get; } = segment;
}