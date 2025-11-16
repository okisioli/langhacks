using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using LanguageTools.Subs.WPF.Models;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentGrid : Grid
{
    private int lastIndex = 0;

    protected override void OnVisualChildrenChanged(DependencyObject visualAdded, DependencyObject visualRemoved)
    {
        base.OnVisualChildrenChanged(visualAdded, visualRemoved);
        Debug.WriteLine("OnVisualChildrenChanged");
        
        lastIndex = 0;

        foreach (UIElement child in Children)
        {
            if (child is FrameworkElement { DataContext: Segment segment })
            {
                Debug.WriteLine($"SEGMENT {segment} got Z-index: {lastIndex}");
                SetZIndex(child, lastIndex);
                lastIndex--;
            }
            else
            {
                Debug.WriteLine(child.ToString());
            }
        }
    }
}