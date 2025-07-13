namespace LanguageTools.Telegram;

public class StateManager
{
    private readonly Dictionary<long, string> TargetLanguage = new();

    private readonly Dictionary<long, string> LastMessage = new();
    
    public string GetTargetLanguage(long chatId)
    {
        return TargetLanguage.GetValueOrDefault(chatId) ?? "en";
    }

    public void SetTargetLanguage(long chatId, string language)
    {
        TargetLanguage[chatId] = language;
    }
    
    public string GetLastMessage(long chatId)
    {
        return LastMessage.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastMessage(long chatId, string translation)
    {
        LastMessage[chatId] = translation;
    }
}