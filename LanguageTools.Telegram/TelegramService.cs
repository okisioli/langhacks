using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Telegram.DTO;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Telegram;

public class TelegramService
{
    private readonly string botToken;
    private readonly MediaService mediaService;
    private readonly MediaDownloadService mediaDownloadService;
    private readonly TranslateService translateService;
    private readonly TranscribeService transcribeService;
    private readonly HttpClient httpClient;

    public TelegramService(
        MediaService mediaService,
        MediaDownloadService mediaDownloadService,
        TranslateService translateService,
        TranscribeService transcribeService,
        HttpClient httpClient)
    {
        this.mediaService = mediaService;
        this.mediaDownloadService = mediaDownloadService;
        this.translateService = translateService;
        this.transcribeService = transcribeService;
        this.httpClient = httpClient;
        
        botToken = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_BOT_TOKEN)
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
            string text = await ProcessVoiceMessage(msg.Voice);
            reply = await TranslateText(text);
        }
        else if (msg.Type == MessageType.VideoNote)
        {
            string text = await ProcessVideoNote(msg.VideoNote);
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

    private async Task<string> ProcessVoiceMessage(Voice voice)
    {
        string tempFilePath = await mediaDownloadService.DownloadAudio(voice);

        string transcript = await transcribeService.TranscribeFile(tempFilePath);
        string translation = await translateService.Translate(transcript, "English"); // TODO language
        
        File.Delete(tempFilePath);
        
        return translation;
    }
    
    private async Task<string> ProcessVideoNote(VideoNote videoNote)
    {
        string tempFilePath = await mediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await mediaService.ExtractAudio(tempFilePath);
        
        string transcript = await transcribeService.TranscribeFile(tempAudioPath);
        string translation = await translateService.Translate(transcript, "English"); // TODO language
        
        File.Delete(tempFilePath);
        File.Delete(tempAudioPath);
        
        return translation;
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