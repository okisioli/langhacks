using System.Collections.Generic;

namespace LanguageTools.Telegram.Services.Telegram;

public class ChatStateManager
{
    private readonly Dictionary<long, string> targetLanguage = new();
    private readonly Dictionary<long, string> lastMessage = new();
    private readonly Dictionary<long, string> lastTranslation = new();
    
    public bool IsBusy { get; set; }
    
    public string GetTargetLanguage(long chatId)
    {
        return targetLanguage.GetValueOrDefault(chatId) ?? "en";
    }

    public void SetTargetLanguage(long chatId, string language)
    {
        targetLanguage[chatId] = language;
    }
    
    public string GetLastMessage(long chatId)
    {
        return lastMessage.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastMessage(long chatId, string message)
    {
        lastMessage[chatId] = message;
    }
    
    public string GetLastTranslation(long chatId)
    {
        return lastTranslation.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastTranslation(long chatId, string message)
    {
        lastTranslation[chatId] = message;
    }
}