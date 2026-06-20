using System.Threading.Tasks;
using LanguageTools.Core.Services;

namespace LanguageTools.Reels.Services;

public class ReelTranslateService(TranslateService translateService)
{
    private const string AdditionalContext =
        """
        The input is SRT subtitles for a short-form social-media video.
        Multiple speakers may interact, use slang, or switch languages; use nearby
        cues as context. Preserve cue numbers, timestamps, and cue boundaries exactly.
        Translate only spoken text and preserve proper names.
        """;

    public async Task<string> TranslateReel(string transcription, string targetLanguage)
    {
        return await translateService.Translate(transcription, targetLanguage, AdditionalContext);
    }
}
