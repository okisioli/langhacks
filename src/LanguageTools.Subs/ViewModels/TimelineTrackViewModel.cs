using System;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using LanguageTools.Subs.Messages;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.ViewModels;

public partial class TimelineTrackViewModel(TimelineViewModel timeline) : ObservableObject
{
    private readonly ObservableCollection<Segment> items = new();
    
    public Language Language { get; init; }
    
    public INotifyCollectionChanged Items => items;
    
    [ObservableProperty]
    private Segment selectedItem;
    
    public TimeSpan Duration => timeline.Duration;
    
    public void RetrySegment(Segment segment)
    {
        WeakReferenceMessenger.Default.Send(new RetrySegmentMessage(segment, Language));
    }

    internal void NotifySegmentAdded(Segment segment)
    {
        items.Add(segment);
    }

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(SelectedItem))
        {
            WeakReferenceMessenger.Default.Send(new ItemSelectedMessage<Segment>(SelectedItem));
        }
    }
}