using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentProgressBar : ProgressBar
{
    public static readonly DependencyProperty SeparatorBrushProperty = DependencyProperty.Register(
        nameof(SeparatorBrush), typeof(SolidColorBrush), typeof(SegmentProgressBar),
        new PropertyMetadata(new SolidColorBrush(Colors.White)));

    public SolidColorBrush SeparatorBrush
    {
        get => (SolidColorBrush)GetValue(SeparatorBrushProperty);
        set => SetValue(SeparatorBrushProperty, value);
    }
    
    public static readonly DependencyProperty ZoomTransformProperty = DependencyProperty.Register(
        nameof(ZoomTransform), typeof(Transform), typeof(SegmentProgressBar), new PropertyMetadata(default(Transform)));

    public Transform ZoomTransform
    {
        get => (Transform)GetValue(ZoomTransformProperty);
        set => SetValue(ZoomTransformProperty, value);
    }
    
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        
        var thumb = GetTemplateChild("PART_Indicator") as FrameworkElement;

        if (thumb is not Grid grid)
            return;

        grid.Children.Add(new Rectangle
        {
            Width = 1,
            HorizontalAlignment = HorizontalAlignment.Right,
            VerticalAlignment = VerticalAlignment.Stretch,
            Fill = SeparatorBrush
        });
    }
}