namespace LanguageTools.Telegram;

public class StateManager
{
    private readonly Dictionary<long, string> TargetLanguage = new();

    private readonly Dictionary<long, string> LastTranslation = new();
    
    public string GetTargetLanguage(long chatId)
    {
        return TargetLanguage.GetValueOrDefault(chatId) ?? "en";
    }

    public void SetTargetLanguage(long chatId, string language)
    {
        TargetLanguage[chatId] = language;
    }
    
    public string GetLastTranslation(long chatId)
    {
        return LastTranslation.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastTranslation(long chatId, string translation)
    {
        LastTranslation[chatId] = translation;
    }
}