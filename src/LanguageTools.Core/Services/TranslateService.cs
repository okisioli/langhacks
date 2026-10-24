using System;
using System.Threading.Tasks;
using LanguageTools.Core.Services.Interfaces;

namespace LanguageTools.Core.Services;

public class TranslateService(IChatService chatService)
{
    private const string SystemPromptDetectLanguage =
        """
        Identify the predominant spoken language in the provided text.
        Ignore subtitle numbers, timestamps, and formatting.
        Respond with only its two-letter ISO 639-1 language code.
        """;
    
    private const string SystemPromptReformulate =
        """
        Given this sentence or piece of text, please provide any alternative way
        of expressing the same thing, using different words. The goal is for the user
        to learn a language, and there's always multiple ways of saying the same thing.
        """ ;
    
    private static string SystemPromptTranslate(string targetLanguage) =>
        $"""
         Please always respond by translating the provided message into the following language: {targetLanguage}.
         Please never 'reply' or 'answer', only repeat what you receive in the target language.
         The source of the message might be direct text input, a voice message transcription,
         or even a reel / clip being forwarded among users.
         """;

    public async Task<string> DetectLanguage(string text)
    {
        return await chatService.Complete(SystemPromptDetectLanguage, text);
    }
    
    public async Task<string> Translate(string text, string targetLanguage, string? additionalContext = null)
    {
        string systemPrompt = SystemPromptTranslate(targetLanguage)
            + Environment.NewLine + Constants.PromptProfanityOverride
            + Environment.NewLine + additionalContext ?? string.Empty;
        
        Console.WriteLine($"About to translate into '{targetLanguage}'; input text:");
        return await chatService.Complete(systemPrompt, text);
    }

    public async Task<string> Reformulate(string text, string targetLanguage)
    {
        return await chatService.Complete(
            SystemPromptReformulate + Environment.NewLine
                + $"Write all alternatives in the following language: {targetLanguage}.", text);
    }
}
