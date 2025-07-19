using LanguageTools.Core.Services.OpenAI;

namespace LanguageTools.Telegram;

public class MultiPurposeTranslateService : TranslateServiceBase
{
    private TranslationMode currentMode;

    public MultiPurposeTranslateService(string apiKey) : base(apiKey)
    {
    }

    public void SetMode(TranslationMode mode)
    {
        this.currentMode = mode;
    }

    protected override string GetSystemPrompt(string targetLanguage)
    {
        return
            $"""
             Please always respond by translating the provided message into the following language: {targetLanguage}.
             Please never 'reply' or 'answer', only repeat what you receive in the target language.
             The source of the message might be direct text input, a voice message transcription,
             or even a reel / clip being forwarded among users.
             """
            + Environment.NewLine
            + Core.Constants.PROMPT_PROFANITY_OVERRIDE;
    }
}