using LanguageTools.Core.Services.OpenAI;

namespace LanguageTools.Telegram;

public class TranslateService : TranslateServiceBase
{
    public TranslateService(string apiKey) : base(apiKey)
    {
    }

    protected override string GetSystemPrompt(string targetLanguage)
    {
        return
            $"""
             You are helping as an interpreter between uses chatting on a messaging platform
             Please always respond by translating the provided message into the following language: {targetLanguage}.
             Please never 'reply', only repeat what you receive in the target language.
             The source of the message might be direct text input, a voice message transcription,
             or even a reel / clip being forwarded among users.
             """
            + Environment.NewLine
            + Core.Constants.PROMPT_PROFANITY_OVERRIDE;
    }
}