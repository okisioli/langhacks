using System;
using LanguageTools.Core.Models;

namespace LanguageTools.Editor.Models;

public class SegmentStateEventArgs : EventArgs
{
    public bool IsForAllTracks => Language == null;
    
    public Segment Segment { get; init; }
    
    public Language? Language { get; init; }
    
    public SegmentState State { get; init; }
}