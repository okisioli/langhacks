using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.ViewModels;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentPanel : Panel
{
    public static readonly DependencyProperty DurationProperty = DependencyProperty.Register(
        nameof(Duration), typeof(TimeSpan), typeof(SegmentPanel), new PropertyMetadata(TimeSpan.Zero));

    public TimeSpan Duration
    {
        get => (TimeSpan)GetValue(DurationProperty);
        set => SetValue(DurationProperty, value);
    }
    
    protected override Size ArrangeOverride(Size finalSize)
    {
        if (Duration == TimeSpan.Zero && InternalChildren.Count > 0)
            throw new InvalidOperationException("DurationMs cannot be umset when there are Segments present");
        
        double currentLeft = 0;

        for (int i = 0; i < InternalChildren.Count; i++)
        {
            var child = InternalChildren[i];
            var childRect = IsItemsHost && child is FrameworkElement { DataContext: SegmentViewModel segment }
                ? ArrangeSegment(segment.Segment)
                : ArrangeArbitraryChild();
            
            child.Arrange(childRect);
            currentLeft += childRect.Width;
        }

        Rect ArrangeSegment(Segment segment)
        {
            TimeSpan segmentDuration = segment.EndTime - segment.StartTime;
            double segmentMs = segmentDuration.TotalMilliseconds;
            double factor = segmentMs / Duration.TotalMilliseconds;
            var width = finalSize.Width * factor;
            // Debug.WriteLine($"PANEL Arrange segment; left: {currentLeft}, factor: {factor}; width: {width}");
            return new Rect(currentLeft, 0, width, finalSize.Height);
        }

        Rect ArrangeArbitraryChild()
        {
            var width = finalSize.Width / InternalChildren.Count;
            return new Rect(currentLeft, 0, width, finalSize.Height);
        }
        
        return base.ArrangeOverride(finalSize);
    }
}