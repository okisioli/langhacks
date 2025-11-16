using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Shapes;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentProgressBar : ProgressBar
{
    public override void OnApplyTemplate()
    {
        base.OnApplyTemplate();
        
        var thumb = GetTemplateChild("PART_Indicator") as FrameworkElement;

        if (thumb is Grid grid)
        {
            var rect = new Rectangle();
            rect.Width = 3;
            rect.HorizontalAlignment = HorizontalAlignment.Right;
            rect.VerticalAlignment = VerticalAlignment.Stretch;
            rect.Fill = new SolidColorBrush(Colors.BlueViolet);
            grid.Children.Add(rect);
        }
    }
}