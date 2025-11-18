using System;
using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LanguageTools.Subs.Models;

public partial class Segment : ObservableObject
{
    private readonly Dictionary<string, string> translations = new();

    [ObservableProperty] private TimeSpan startTime;
    [ObservableProperty] private TimeSpan endTime;
    [ObservableProperty] private bool isSilence;

    public string Transcript { get; internal set; }
    
    public Language Language { get; }
    
    [ObservableProperty] private SegmentState state = SegmentState.Idle;
    [ObservableProperty] private string translatedText;

    internal Segment(Language language)
    {
        Language = language;
    }
}