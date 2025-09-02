using System.Net.Http.Headers;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Telegram.Services;

public class TelegramMessageService
{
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
    
    private readonly ITelegramBotClient botClient;

    private int? progressMessageId;
    private int? pleaseWaitMessageId;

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
        
        string botToken = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_BOT_TOKEN)
            ?? throw new Exception("Bot token environment variable not set");
        
        botClient = new TelegramBotClient(botToken);
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message == null)
            return;

        var msg = update.Message;
        long chatId = msg.Chat.Id;

        if (stateManager.IsBusy)
        {
            await botClient.SendMessage(chatId, "⏰ Please wait..");
            return;
        }

        stateManager.IsBusy = true;

        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");

        string? reply = null;
        
        await botClient.SendChatAction(chatId, ChatAction.Typing);
        
        switch (msg.Type)
        {
            case MessageType.Voice:
                _ = ProcessVoiceMessage(chatId, msg.Voice!);
                break;
            case MessageType.VideoNote:
                _ = ProcessVideoNote(chatId, msg.VideoNote!);
                break;
            case MessageType.Text when msg.Text?.StartsWith('/') ?? false:
                _ = HandleSlashCommand(chatId, msg.Text);
                stateManager.IsBusy = false;
                break;
            case MessageType.Text when Uri.TryCreate(msg.Text, UriKind.Absolute, out Uri? uri):
                _ = ProcessReelUrl(chatId, uri);
                break;
            case MessageType.Text when msg.Text is not null:
                _ = TranslateText(chatId, msg.Text);
                break;
        }

        stateManager.IsBusy = false;
    }
    
    private async Task TranslateText(long chatId, string sourceText)
    {
        stateManager.SetLastMessage(chatId, sourceText);

        string translation = await translateService.Translate(sourceText,
            stateManager.GetTargetLanguage(chatId));
        
        stateManager.SetLastTranslation(chatId, translation);
        
        await botClient.SendMessage(chatId, translation);
    }

    private async Task ProcessVoiceMessage(long chatId, Voice voice)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await telegramMediaDownloadService.DownloadAudio(voice);

        string transcript = await speechService.TranscribeFile(tempFilePath);
        string translation = await translateService.Translate(transcript, stateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        
        await SendReply(chatId, translation);
    }
    
    private async Task ProcessVideoNote(long chatId, VideoNote videoNote)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await telegramMediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await audioExtractService.ExtractAudio(tempFilePath);
        
        string transcript = await speechService.TranscribeFile(tempAudioPath);
        string translation = await translateService.Translate(transcript, stateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        DeleteFile(tempAudioPath);
        
        await SendReply(chatId, translation);
    }

    private async Task ProcessReelUrl(long chatId, Uri uri)
    {
        // TODO handle arbitrary URL that is not supported by yt-dlp
        
        string? videoFile = await reelDownloadService.DownloadVideo(uri.AbsoluteUri);;
        
        // TODO most of this method's code is duplicated in Telegram and CLI apps - unify

        if (videoFile == null)
        {
            await SendReply(chatId, "🚫 Error downloading video file.");
            return;    
        }
        
        speechService.Timestamps = true;
        string targetLanguage = stateManager.GetTargetLanguage(chatId);

        string audioFile = await audioExtractService.ExtractAudio(videoFile);
        string transcript = await speechService.TranscribeFile(audioFile);
        string translation = await reelTranslateService.TranslateReel(transcript, targetLanguage);

        string targetPath = Path.Combine(Constants.GetFullPublicFolderPath(),
            Path.GetFileName(videoFile));
        
        File.Move(videoFile, targetPath);
        File.Delete(audioFile);
        
        string subtitlesPath = await reelDownloadService.SaveSubtitles(Path.GetFileName(videoFile), targetLanguage, translation);

        if (!await audioExtractService.ConvertSubtitles(subtitlesPath))
        {
            await SendReply(chatId, "🚫 Error creating or converting subtitles.");
            return;
        }
        
        // TODO handle caching (Linear DEF-37)

        string response = $"{Constants.GetServerUrl()}/api/telegram/view?lang={targetLanguage}" +
            $"&v={Path.GetFileNameWithoutExtension(videoFile)}";
        
        await SendReply(chatId, response);
    }

    private async Task SendReply(long chatId, string reply)
    {
        await botClient.SendMessage(chatId, reply);
        stateManager.IsBusy = false;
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
                await botClient.SendMessage(chatId, "👍");
                break;
            
            case "alt" when !string.IsNullOrEmpty(lastMessage):
                string alternative = await translateService.Reformulate(stateManager.GetLastTranslation(chatId));
                stateManager.SetLastTranslation(chatId, alternative);
                await botClient.SendMessage(chatId, alternative);
                break;
            
            case "speak" when !string.IsNullOrEmpty(lastMessage):
                string translation = stateManager.GetLastTranslation(chatId);
                var voiceMessage = await speechService.GenerateSpeech(translation);
                var stream = new MemoryStream(voiceMessage.ToArray());
                var inputFile = new InputFileStream(stream, fileName: "voice.ogg");
                await botClient.SendVoice(chatId, inputFile);
                break;
            
            case "reel": // TODO accept just pure URLs without the /reel command
                break;
            
            default:
                await botClient.SendMessage(chatId, "❓");
                break;
        }
    }
    
    private void DeleteFile(string path)
    {
        Console.WriteLine($"Deleting file {Path.GetFullPath(path)}");
        File.Delete(path);
    }
}