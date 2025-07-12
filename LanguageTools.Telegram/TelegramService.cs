using Telegram.Bot.Types;

namespace LanguageTools.Telegram;

public class TelegramService
{
    private readonly string botToken;
    private readonly HttpClient httpClient;

    public TelegramService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        botToken = Environment.GetEnvironmentVariable("DEV_APIKEY_TELEGRAM_TRANSLATORBOT")
            ?? throw new Exception("Bot token environment variable not set");
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message != null)
        {
            Console.WriteLine($"From: {update.Message.From?.Username}");
            Console.WriteLine($"Text: {update.Message.Text}");
        }
        
        await SendMessage(update.Message?.Chat.Id.ToString() ?? "", "Hello, Oliver!");
    }
    
    private async Task SendMessage(string chatId, string message)
    {
        var url = $"https://api.telegram.org/bot{botToken}/sendMessage";

        var content = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("chat_id", chatId),
            new KeyValuePair<string, string>("text", message)
        });
        
        await httpClient.PostAsync(url, content);
    }
}