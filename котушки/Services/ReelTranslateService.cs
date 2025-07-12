using котушки.Services.OpenAI;

namespace котушки.Services;

public class ReelTranslateService : TranslateServiceBase
{
    protected override string GetSystemPrompt(string targetLanguage)
    {
        return $"""
            You are given an audio transcription that is most likely 
            either in Ukrainian or Russian. Please translate it to 
            {targetLanguage} while keeping the timestamps intact.
            """;
    }
}