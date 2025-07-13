namespace LanguageTools.Telegram;

public class StateManager
{
    private readonly Dictionary<long, string> languagePerChatId = new();
    
    public void SetTargetLanguage(long chatId, string language)
    {
        languagePerChatId[chatId] = language;
    }
    
    public string GetTargetLanguage(long chatId)
    {
        return languagePerChatId.GetValueOrDefault(chatId, "en");
    }
}