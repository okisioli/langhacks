using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Reels.Services;

public class ReelTranslateService(TranslateService translateService, IPromptProvider prompts)
{
    public async Task<string> TranslateReel(string transcription, string targetLanguage)
    {
        return await translateService.Translate(transcription, targetLanguage, prompts.Get(LanguagePrompts.ReelTranslation));
    }
}
