using System.Threading.Tasks;
using LanguageTools.Core.Services;

namespace LanguageTools.Reels.Services;

public class ReelTranslateService(TranslateService translateService)
{
    private const string AdditionalContext = 
        $"""
          The text to be translated in a transcription of social media content
          like an Instagram Reel or a TikTok. It can be anything, from a piece
          of standup comedy, through a street prank, to political commentary.
          """;

    public async Task<string> TranslateReel(string transcription, string targetLanguage)
    {
        return await translateService.Translate(transcription, targetLanguage, AdditionalContext);
    }
}