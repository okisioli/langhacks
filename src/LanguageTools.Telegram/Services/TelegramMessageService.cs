using System.Net.Http.Headers;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Telegram.Services;

public class TelegramMessageService
{
    private readonly string botToken;
    
    // Media extraction
    private readonly AudioExtractService audioExtractService;
    private readonly TelegramMediaDownloadService telegramMediaDownloadService;
    private readonly ReelDownloadService reelDownloadService;
    
    // Translation
    private readonly TranslateService translateService;
    private readonly ReelTranslateService reelTranslateService;
    
    // AI dependencies
    private readonly ISpeechService speechService;
    
    private readonly StateManager stateManager;
    private readonly HttpClient httpClient;

    public TelegramMessageService(
        AudioExtractService audioExtractService,
        TelegramMediaDownloadService telegramMediaDownloadService,
        TranslateService translateService,
        ReelTranslateService reelTranslateService,
        ISpeechService speechService,
        ReelDownloadService reelDownloadService)
    {
        this.audioExtractService = audioExtractService;
        this.telegramMediaDownloadService = telegramMediaDownloadService;
        this.translateService = translateService;
        this.speechService = speechService;
        this.reelDownloadService = reelDownloadService;
        this.reelTranslateService = reelTranslateService;
        
        httpClient = new HttpClient();
        stateManager = new StateManager();
        
        botToken = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_BOT_TOKEN)
            ?? throw new Exception("Bot token environment variable not set");
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message == null)
            return;

        var msg = update.Message;
        long chatId = msg.Chat.Id;

        if (stateManager.IsBusy)
        {
            ShowBusyMessage(chatId);
            return;
        }

        stateManager.IsBusy = true;

        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");

        string? reply = null;
        
        await SendTypingIndicatorAsync(botToken, chatId);
        
        if (msg.Type == MessageType.Voice)
        {
            string text = await ProcessVoiceMessage(chatId, msg.Voice!);
            reply = await TranslateText(chatId, text);
        }
        else if (msg.Type == MessageType.VideoNote)
        {
            string text = await ProcessVideoNote(chatId, msg.VideoNote!);
            reply = await TranslateText(chatId, text);
        }
        else if (msg.Type == MessageType.Text)
        {
            if (msg.Text!.StartsWith('/')) 
            {
                await HandleSlashCommand(chatId, msg.Text);
                stateManager.IsBusy = false;
                return;
            }
            
            if (Uri.TryCreate(msg.Text, UriKind.Absolute, out Uri? uri))
            {
                reply = await ProcessReelUrl(chatId, uri);
            }
            else
            {
                reply = await TranslateText(chatId, msg.Text);
            }
        }
        
        stateManager.IsBusy = false;
        
        await SendMessage(chatId, reply);
    }

    private async Task<string> TranslateText(long chatId, string sourceText)
    {
        stateManager.SetLastMessage(chatId, sourceText);

        string translation = await translateService.Translate(sourceText,
            stateManager.GetTargetLanguage(chatId));
        
        stateManager.SetLastTranslation(chatId, translation);
        
        return translation;
    }

    private async Task<string> ProcessVoiceMessage(long chatId, Voice voice)
    {
        string tempFilePath = await telegramMediaDownloadService.DownloadAudio(voice);

        string transcript = await speechService.TranscribeFile(tempFilePath);
        string translation = await translateService.Translate(transcript, stateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        
        return translation;
    }
    
    private async Task<string> ProcessVideoNote(long chatId, VideoNote videoNote)
    {
        string tempFilePath = await telegramMediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await audioExtractService.ExtractAudio(tempFilePath);
        
        string transcript = await speechService.TranscribeFile(tempAudioPath);
        string translation = await translateService.Translate(transcript, stateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        DeleteFile(tempAudioPath);
        
        return translation;
    }

    private async Task<string> ProcessReelUrl(long chatId, Uri uri)
    {
        // TODO handle arbitrary URL that is not supported by yt-dlp

        string videoFile = await reelDownloadService.DownloadVideo(uri.AbsoluteUri);;
        string audioFile = await audioExtractService.ExtractAudio(videoFile);
        
        string transcript = await speechService.TranscribeFile(audioFile);
        string translation = await reelTranslateService.TranslateReel(transcript,
            stateManager.GetTargetLanguage(chatId));
        
        // TODO keep files cached for a couple of days
        DeleteFile(videoFile);
        DeleteFile(audioFile);
        
        return translation;
    }

    private async Task SendMessage(long? chatId, string message)
    {
        if (chatId == null)
            return;

        string url = $"https://api.telegram.org/bot{botToken}/sendMessage";

        var payload = new Dictionary<string, string>
        {
            [Constants.KEY_CHAT_ID] = chatId.ToString(),
            [Constants.KEY_TEXT] = message
        };
        
        var content = new FormUrlEncodedContent(payload);
        await httpClient.PostAsync(url, content);
    }
    
    public async Task SendVoiceAsync(long chatId, BinaryData speechData)
    {
        using var content = new MultipartFormDataContent();

        var voiceContent = new StreamContent(speechData.ToStream());
        voiceContent.Headers.ContentType = new MediaTypeHeaderValue("audio/mpeg");

        content.Add(voiceContent, "voice", "voice.mp3");
        content.Add(new StringContent(chatId.ToString()), Constants.KEY_CHAT_ID);

        var response = await httpClient.PostAsync($"https://api.telegram.org/bot{botToken}/sendVoice", content);
        response.EnsureSuccessStatusCode();
    }
    
    public async Task SendTypingIndicatorAsync(string botToken, long chatId)
    {
        var payload = new Dictionary<string, string>
        {
            [Constants.KEY_CHAT_ID] = chatId.ToString(),
            [Constants.KEY_ACTION] = "typing"
        };

        var content = new FormUrlEncodedContent(payload);
        var response = await httpClient.PostAsync($"https://api.telegram.org/bot{botToken}/sendChatAction", content);
        response.EnsureSuccessStatusCode();
    }

    private async Task HandleSlashCommand(long chatId, string command)
    {
        if (!command.StartsWith('/'))
            return;
        
        string[] split = command[1..].Split(' ');
        string lastMessage = stateManager.GetLastMessage(chatId);

        switch (split[0])
        {
            case "to" when split.Length == 2:
                stateManager.SetTargetLanguage(chatId, split[1]);
                await SendMessage(chatId, "👍");
                break;
            case "alt" when !string.IsNullOrEmpty(lastMessage):
                string alternative = await translateService.Reformulate(stateManager.GetLastTranslation(chatId));
                stateManager.SetLastTranslation(chatId, alternative);
                await SendMessage(chatId, alternative);
                break;
            case "speak" when !string.IsNullOrEmpty(lastMessage):
                string translation = stateManager.GetLastTranslation(chatId);
                var voiceMessage = await speechService.GenerateSpeech(translation);
                await SendVoiceAsync(chatId, voiceMessage);
                break;
            case "reel": // TODO accept just pure URLs without the /reel command
                break;
            default:
                await SendMessage(chatId, "❓");
                break;
        }
    }

    private async Task ShowBusyMessage(long chatId)
    {
        await SendMessage(chatId, "⏰ Please wait..");
    }
    
    private void DeleteFile(string path)
    {
        Console.WriteLine($"Deleting file {Path.GetFullPath(path)}");
        File.Delete(path);
    }
}