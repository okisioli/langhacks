using System;
using System.Collections.Generic;

namespace LanguageTools.Subs.Models;

public class LanguageTrack(Language? language)
{
    private Language? language = language;
        
    internal List<Segment> SegmentsInternal = new();

    public IReadOnlyList<Segment> Segments => SegmentsInternal;
    
    public bool IsOriginal => Language == null;

    public Language? Language
    {
        get => language;

        set
        {
            if (!IsOriginal)
                throw new InvalidOperationException("Language has already been set.");
            
            language = value;
        }
    }
}