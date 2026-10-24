using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Server.Configuration;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Server.Services.Telegram;

public class ChatService
{
    // Media extraction
    private readonly long chatId;
    private readonly AudioExtractService audioExtractService;
    private readonly MediaDownloadService mediaDownloadService;
    private readonly ReelSubmissionService reelSubmissionService;
    
    // Translation
    private readonly TranslateService translateService;
    private readonly string publicBaseUrl;
    
    // AI dependencies
    private readonly ISpeechService speechService;
    
    private readonly ChatStateManager chatStateManager;
    
    private readonly ITelegramBotClient botClient;

    private int? progressMessageId;
    private int? pleaseWaitMessageId;

    public ChatService(long chatId,
        AudioExtractService audioExtractService,
        MediaDownloadService mediaDownloadService,
        TranslateService translateService,
        ISpeechService speechService,
        ReelSubmissionService reelSubmissionService,
        ITelegramBotClient botClient,
        TelegramOptions telegramOptions)
    {
        this.chatId = chatId;
        this.audioExtractService = audioExtractService;
        this.mediaDownloadService = mediaDownloadService;
        this.translateService = translateService;
        this.speechService = speechService;
        this.reelSubmissionService = reelSubmissionService;
        this.botClient = botClient;
        publicBaseUrl = telegramOptions.PublicBaseUrl.TrimEnd('/');

        chatStateManager = new ChatStateManager();
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message == null)
            return;

        var msg = update.Message;

        if (chatStateManager.IsBusy)
        {
            await botClient.SendMessage(chatId, "⏰ Please wait..");
            return;
        }

        chatStateManager.IsBusy = true;

        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");

        string? reply = null;
        
        await botClient.SendChatAction(chatId, ChatAction.Typing);
        
        switch (msg.Type)
        {
            case MessageType.Voice:
                _ = ProcessVoiceMessage(msg.Voice!);
                break;
            case MessageType.VideoNote:
                _ = ProcessVideoNote(msg.VideoNote!);
                break;
            case MessageType.Text when msg.Text?.StartsWith('/') ?? false:
                _ = HandleSlashCommand(msg.Text);
                chatStateManager.IsBusy = false;
                break;
            case MessageType.Text when Uri.TryCreate(msg.Text, UriKind.Absolute, out Uri? uri):
                _ = ProcessReelUrl(uri);
                break;
            case MessageType.Text when msg.Text is not null:
                _ = TranslateText(msg.Text);
                break;
        }

        chatStateManager.IsBusy = false;
    }
    
    private async Task TranslateText(string sourceText)
    {
        chatStateManager.SetLastMessage(chatId, sourceText);

        string translation = await translateService.Translate(sourceText,
            chatStateManager.GetTargetLanguage(chatId));
        
        chatStateManager.SetLastTranslation(chatId, translation);
        
        await botClient.SendMessage(chatId, translation);
    }

    private async Task ProcessVoiceMessage(Voice voice)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await mediaDownloadService.DownloadAudio(voice);

        string transcript = await speechService.TranscribeFile(tempFilePath);
        string translation = await translateService.Translate(transcript, chatStateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        
        await SendReply(translation);
    }
    
    private async Task ProcessVideoNote(VideoNote videoNote)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await mediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await audioExtractService.ExtractAudio(tempFilePath);
        
        string transcript = await speechService.TranscribeFile(tempAudioPath);
        string translation = await translateService.Translate(transcript, chatStateManager.GetTargetLanguage(chatId));
        
        DeleteFile(tempFilePath);
        DeleteFile(tempAudioPath);
        
        await SendReply(translation);
    }

    private async Task ProcessReelUrl(Uri uri)
    {
        try
        {
            string playerUrl = await reelSubmissionService.TranslateAsync(
                uri.AbsoluteUri, chatStateManager.GetTargetLanguage(chatId));
            await SendReply(publicBaseUrl + playerUrl);
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Error processing reel: {exception}");
            await SendReply("🚫 Could not process this reel. Check that the link is public and downloadable, then try again.");
        }
    }

    private async Task SendReply(string reply)
    {
        await botClient.SendMessage(chatId, reply);
        chatStateManager.IsBusy = false;
    }
    
    private async Task HandleSlashCommand(string command)
    {
        if (!command.StartsWith('/'))
            return;
        
        string[] split = command[1..].Split(' ');
        string lastMessage = chatStateManager.GetLastMessage(chatId);

        switch (split[0])
        {
            case "to" when split.Length == 2:
                chatStateManager.SetTargetLanguage(chatId, split[1]);
                await botClient.SendMessage(chatId, "👍");
                break;
            
            case "alt" when !string.IsNullOrEmpty(lastMessage):
                string alternative = await translateService.Reformulate(chatStateManager.GetLastTranslation(chatId));
                chatStateManager.SetLastTranslation(chatId, alternative);
                await botClient.SendMessage(chatId, alternative);
                break;
            
            case "speak" when !string.IsNullOrEmpty(lastMessage):
                string translation = chatStateManager.GetLastTranslation(chatId);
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
