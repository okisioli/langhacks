using LanguageTools.Core.Services.OpenAI;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Telegram;

public class TelegramService
{
    private readonly string botToken;
    private readonly TranslateService translateService;
    private readonly TranscribeService transcribeService;
    private readonly HttpClient httpClient;

    public TelegramService(
        TranslateService translateService,
        TranscribeService transcribeService,
        HttpClient httpClient)
    {
        this.translateService = translateService;
        this.transcribeService = transcribeService;
        this.httpClient = httpClient;
        botToken = Environment.GetEnvironmentVariable("DEV_APIKEY_TELEGRAM_TRANSLATORBOT")
            ?? throw new Exception("Bot token environment variable not set");
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message == null)
            return;

        var msg = update.Message;

        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");

        string? reply = null;
        
        if (msg.Type == MessageType.Voice)
        {
            string text = await TranscribeAudio();
            reply = await TranslateText(text);
        }
        else if (msg.Type == MessageType.VideoNote)
        {
            string audioFilePath = await ExtractAudio();
            string text = await TranscribeAudio();
            reply = await TranslateText(text);
        }
        else if (msg.Type == MessageType.Text)
        {
            reply = await TranslateText(msg.Text);
        }
        
        await SendMessage(msg?.Chat.Id.ToString() ?? "",
            reply ?? "Sorry, I don't understand what you said.");
    }

    private async Task<string> TranslateText(string sourceText)
    {
        return await translateService.Translate(sourceText, "en");
    }

    private async Task<string> ExtractAudio()
    {
        //throw new NotImplementedException();
        return await Task.FromResult("");
    }

    private async Task<string> TranscribeAudio()
    {
        //throw new NotImplementedException();
        return await Task.FromResult("");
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