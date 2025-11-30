using System;

namespace LanguageTools.Subs.Models;

public class LanguageTrack(Language? language)
{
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