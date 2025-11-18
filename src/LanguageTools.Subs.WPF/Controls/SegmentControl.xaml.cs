using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.ViewModels;

namespace LanguageTools.Subs.WPF.Controls;

public partial class SegmentControl : UserControl
{
    private MainViewModel ViewModel => DataContext as MainViewModel;
    
    public SegmentControl()
    {
        InitializeComponent();
    }

    private void UIElement_OnMouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is FrameworkElement fe && fe.DataContext is Segment segment)
            ViewModel.RetrySegment(segment);
    }
}