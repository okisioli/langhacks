using System;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Core.Services;

public class TranslateService(IChatService chatService, IPromptProvider prompts, ILoggerFactory loggerFactory)
{
    private readonly ILogger logger = loggerFactory.CreateLogger<TranslateService>();

    public async Task<string> DetectLanguage(string text)
    {
        return await chatService.Complete(prompts.Get(LanguagePrompts.DetectLanguage), text);
    }
    
    public async Task<string> Translate(string text, string targetLanguage, string? additionalContext = null)
    {
        string systemPrompt = prompts.Get(LanguagePrompts.Translate)
            .Replace("{targetLanguage}", targetLanguage, StringComparison.Ordinal)
            + Environment.NewLine + prompts.Get(LanguagePrompts.ProfanityOverride)
            + Environment.NewLine + additionalContext;
        
        logger.LogInformation("Translating into {TargetLanguage}.", targetLanguage);
        return await chatService.Complete(systemPrompt, text);
    }

    public async Task<string> Reformulate(string text, string targetLanguage)
    {
        string systemPrompt = prompts.Get(LanguagePrompts.Reformulate)
            .Replace("{targetLanguage}", targetLanguage, StringComparison.Ordinal);
        return await chatService.Complete(systemPrompt, text);
    }
}
