using System.Collections.Generic;

namespace LanguageTools.Server.Services.Telegram;

public class ChatStateManager
{
    private readonly Dictionary<long, string> targetLanguage = new();
    private readonly Dictionary<long, string> lastMessage = new();
    private readonly Dictionary<long, string> lastTranslation = new();
    private readonly Dictionary<long, string> lastReply = new();
    
    public string GetTargetLanguage(long chatId)
    {
        return targetLanguage.GetValueOrDefault(chatId) ?? "en";
    }

    public void SetTargetLanguage(long chatId, string language)
    {
        if (string.Equals(GetTargetLanguage(chatId), language, System.StringComparison.OrdinalIgnoreCase))
            return;

        targetLanguage[chatId] = language;
        // Keep the original input so follow-up commands can translate it into the new language.
        lastTranslation.Remove(chatId);
        lastReply.Remove(chatId);
    }
    
    public string GetLastMessage(long chatId)
    {
        return lastMessage.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastMessage(long chatId, string message)
    {
        lastMessage[chatId] = message;
        lastTranslation.Remove(chatId);
        lastReply.Remove(chatId);
    }
    
    public string GetLastTranslation(long chatId)
    {
        return lastTranslation.GetValueOrDefault(chatId) ?? string.Empty;
    }
    
    public void SetLastTranslation(long chatId, string message)
    {
        lastTranslation[chatId] = message;
        lastReply[chatId] = message;
    }

    public string GetLastReply(long chatId)
    {
        return lastReply.GetValueOrDefault(chatId) ?? string.Empty;
    }

    public void SetLastReply(long chatId, string message)
    {
        lastReply[chatId] = message;
    }
}
