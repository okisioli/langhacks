using LanguageTools.Core.Services.OpenAI;

namespace LanguageTools.Reels.Services;

public class ReelTranslateService : TranslateServiceBase
{
    public ReelTranslateService(string apiKey) : base(apiKey)
    {
    }

    protected override string GetSystemPrompt(string targetLanguage)
    {
        return $"""
            You are given an audio transcription that is most likely 
            either in Ukrainian or Russian. Please translate it to 
            {targetLanguage} while keeping the timestamps intact.
            """;
    }
}