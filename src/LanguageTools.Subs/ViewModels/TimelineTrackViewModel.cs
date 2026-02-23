using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using LanguageTools.Core.Models;
using LanguageTools.Subs.Messages;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public partial class TimelineTrackViewModel : ObservableObject
{
    private readonly ObservableCollection<SegmentViewModel> items = new();
    private readonly TimelineViewModel timeline;
    
    [ObservableProperty]
    private SegmentViewModel selectedItem;

    public LanguageTrack Track { get; }
    
    public Language? Language => Track.Language;
    
    public IReadOnlyList<SegmentViewModel> Items => items;

    public TimelineTrackViewModel(LanguageTrack track, TimelineViewModel timeline)
    {
        this.timeline = timeline;
        Track = track;
    }

    public TimeSpan Duration => timeline.Duration;
    
    public void RetrySegment(Segment segment)
    {
        WeakReferenceMessenger.Default.Send(new RetrySegmentMessage(segment, Language));
    }

    internal void NotifySegmentAdded(Segment segment)
    {
        items.Add(new SegmentViewModel(segment));
    }
    
    public void NotifySegmentStateChanged(Segment segment, SegmentState state)
    {
        if (items.FirstOrDefault(x => x.Segment == segment) is { } vm)
            vm.State = state;
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(SelectedItem))
        {
            WeakReferenceMessenger.Default.Send(new ItemSelectedMessage<SegmentViewModel>(SelectedItem));
        }
    }
}