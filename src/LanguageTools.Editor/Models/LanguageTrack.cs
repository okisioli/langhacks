using System;
using System.Collections.Generic;
using System.Linq;
using LanguageTools.Core.Models;

namespace LanguageTools.Editor.Models;

public class LanguageTrack(Language? language)
{
    private Language? language = language;
        
    internal Dictionary<Segment, string> SegmentsInternal = new();

    public IReadOnlyList<Segment> Segments => SegmentsInternal.Keys.ToList();
    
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