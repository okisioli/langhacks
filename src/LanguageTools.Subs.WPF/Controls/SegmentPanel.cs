using System.Windows;
using System.Windows.Controls;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentPanel : Panel
{
    protected override Size ArrangeOverride(Size finalSize)
    {
        int childCount = Children.Count;
        double currentLeft = 0;

        if (IsItemsHost)
        {
            for (int i = 0; i < childCount; i++)
            {
                var child = InternalChildren[i];
                
                if (child is FrameworkElement { DataContext: Segment segment }) 
                {
                    double factor = segment.Percent;
                    var width = finalSize.Width * factor;
                    var rect = new Rect(currentLeft, 0, width, finalSize.Height);
                    child.Arrange(rect);
                    currentLeft += width;
                }
            }
        }

        else
        {
            for (int i = 0; i < childCount; i++)
            {
                var child = InternalChildren[i];
                var width = finalSize.Width / childCount;
                var rect = new Rect(currentLeft, 0, width, finalSize.Height);
                child.Arrange(rect);
                currentLeft += width;
            }
        }

        return base.ArrangeOverride(finalSize);
    }
}