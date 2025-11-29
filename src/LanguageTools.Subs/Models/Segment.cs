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
    [ObservableProperty] private string translatedText;

    public int Index { get; }
    
    public Language Language { get; }
    
    public string Transcript { get; internal set; }

    internal Segment(int index, Language language)
    {
        Index = index;
        Language = language;
    }
}