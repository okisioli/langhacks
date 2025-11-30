using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LanguageTools.Subs.Models;

public partial class Segment : ObservableObject
{
    [ObservableProperty] private TimeSpan startTime;
    [ObservableProperty] private TimeSpan endTime;
    [ObservableProperty] private bool isSilence; // TODO remove

    public int Index { get; }

    internal Segment(int index)
    {
        Index = index;
    }

    public override string ToString()
    {
        return $"Segment #{Index}: {StartTime} - {EndTime}";
    }
}