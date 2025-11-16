using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace LanguageTools.Subs.WPF.Models;

public partial class Segment : ObservableObject
{
    [ObservableProperty] private TimeSpan startTime;
    [ObservableProperty] private TimeSpan endTime;
    [ObservableProperty] private bool isSilence;
    [ObservableProperty] private double percent;

    public override string ToString()
    {
        return $"{startTime.ToString()} -> {endTime.ToString()} ({Math.Round(percent * 100)}%))";
    }
}