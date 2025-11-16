using System.Windows;
using System.Windows.Controls;

namespace LanguageTools.Subs.WPF.Controls;

public partial class SegmentControl : ItemsControl
{
    public static readonly DependencyProperty ZoomProperty = DependencyProperty.Register(
        nameof(Zoom), typeof(double), typeof(SegmentControl), new PropertyMetadata((double)1));

    // TODO zoom not working
    public double Zoom
    {
        get => (double)GetValue(ZoomProperty);
        set => SetValue(ZoomProperty, value);
    }
    
    public SegmentControl()
    {
        InitializeComponent();
    }
}