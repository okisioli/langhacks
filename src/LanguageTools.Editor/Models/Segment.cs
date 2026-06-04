using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LanguageTools.Editor.Models;

public partial class Segment : ObservableObject
{
    [ObservableProperty] private TimeSpan startTime;
    [ObservableProperty] private TimeSpan endTime;
    [ObservableProperty] private bool isSilence; // TODO remove
    
    [ObservableProperty] private SegmentState state;
    [ObservableProperty] private bool hasError;

    public int Index { get; }

    internal Segment(int index)
    {
        Index = index;
    }

    public override string ToString()
        => $"Segment #{Index}: {StartTime} - {EndTime}";
}