using System.Windows;
using System.Windows.Controls;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.WPF.Controls;

public class SegmentPanel : Panel
{
    protected override Size ArrangeOverride(Size finalSize)
    {
        double currentLeft = 0;

        for (int i = 0; i < InternalChildren.Count; i++)
        {
            var child = InternalChildren[i];
            var childRect = IsItemsHost && child is FrameworkElement { DataContext: Segment segment }
                ? ArrangeSegment(segment)
                : ArrangeArbitraryChild();
            
            child.Arrange(childRect);
            currentLeft += childRect.Width;
        }

        Rect ArrangeSegment(Segment segment)
        {
            double factor = segment.Percent;
            var width = finalSize.Width * factor;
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