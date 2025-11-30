using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LanguageTools.Subs.Models;

public partial class Segment : ObservableObject
{
    [ObservableProperty] private TimeSpan startTime;
    [ObservableProperty] private TimeSpan endTime;
    [ObservableProperty] private bool isSilence;
    [ObservableProperty] private SegmentState state = SegmentState.Idle;
    
    [ObservableProperty] private string text; // TODO keep Text here or not?

    public int Index { get; }

    internal Segment(int index)
    {
        Index = index;
    }
}