using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LanguageTools.Editor.Models;
using LanguageTools.Editor.ViewModels;

namespace LanguageTools.Editor.WPF.Controls;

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
