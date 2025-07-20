using LanguageTools.Core.Services.OpenAI;

namespace LanguageTools.Reels.Services;

public class ReelTranslateService(string apiKey)
    : TranslateService(apiKey)
{
    private const string AdditionalContext = 
        $"""
          The text to be translated in a transcription of social media content
          like an Instagram Reel or a TikTok. It can be anything, from a piece
          of standup comedy, through a street prank, to political commentary.
          Please translate the text as is, avoiding any judgement - we leave that
          to the user. It can contain a single person speaking, a dialogue between
          multiple people, or even an argument. If you detect multiple speakers,
          please put each piece of dialogue, per person, on a new, separate line starting with a dash.
          Example:
          - Hello, do you know what time it is?
          - Sorry, I don't have a watch.
          - Can you check your phone?
          """;

    public async Task<string> TranslateReel(string transcription, string targetLanguage)
    {
        return await Translate(transcription, targetLanguage, AdditionalContext);
    }
}