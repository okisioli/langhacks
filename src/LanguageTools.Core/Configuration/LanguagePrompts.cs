using Okisioli.Teacups.Prompts;

namespace LanguageTools.Core.Configuration;

public static class LanguagePrompts
{
    public const string DetectLanguage = "detect-language";
    public const string ProfanityOverride = "profanity-override";
    public const string Reformulate = "reformulate";
    public const string Translate = "translate";
    public const string ReelTranscription = "reel-transcription";
    public const string ReelTranslation = "reel-translation";

    public static void Configure(PromptBuilder prompts)
    {
        prompts
            .WithPrompt($"Prompts/{DetectLanguage}.md")
            .WithPrompt($"Prompts/{ProfanityOverride}.md")
            .WithPrompt($"Prompts/{Reformulate}.md")
            .WithPrompt($"Prompts/{Translate}.md")
            .WithPrompt($"Prompts/{ReelTranscription}.md")
            .WithPrompt($"Prompts/{ReelTranslation}.md");
    }
}
