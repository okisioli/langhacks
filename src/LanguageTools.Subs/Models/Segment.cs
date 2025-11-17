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
    [ObservableProperty] private double percent;
    [ObservableProperty] private SegmentState state;

    public string Transcript { get; internal set; }
    
    public bool HasTranslation(string language) => translations.ContainsKey(language);

    public string GetTranslation(string language)
    {
        return HasTranslation(language) ? translations[language] : null;
    }

    public void UpdateTranslation(string language, string translation)
    {
        translations[language] = translation;
    }

    public override string ToString()
    {
        return $"{startTime.ToString()} -> {endTime.ToString()} ({Math.Round(percent * 100)}%))";
    }
}