using System;
using System.Threading.Tasks;
using Cyrillic.Convert;

namespace LanguageTools.Reels.Services;

public class LatinRewriteService
{
    public bool CanRewrite(string detectedLanguage)
    {
        return detectedLanguage switch
        {
            "uk" => true,
            "ru" => true,
            _ => false
        };
    }
    
    public async Task<string> RewriteInLatin(string text, string detectedLanguage)
    {
        var conversion = new Conversion();
        await Task.CompletedTask;
        
        return detectedLanguage switch
        {
            "uk" => conversion.UkrainianCyrillicToLatin(text),
            "ru" => conversion.RussianCyrillicToLatin(text),
            _ => throw new ArgumentException($"Language not supported or not in Cyrillic: {detectedLanguage}")
        };
    }
}