using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.ViewModels;

namespace LanguageTools.Subs.WPF.Controls;

public partial class TimelineTrack : ListBox
{
    private TimelineTrackViewModel ViewModel => DataContext as TimelineTrackViewModel;
    
    public TimelineTrack()
    {
        InitializeComponent();
    }

    private void UIElement_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement { DataContext: Segment segment })
        {
            if (e.RightButton == MouseButtonState.Pressed)
                ViewModel.RetrySegment(segment);   
        }
    }
}
