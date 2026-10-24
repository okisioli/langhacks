using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Services;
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
    private readonly ReelDownloadService reelDownloadService;
    
    // Translation
    private readonly TranslateService translateService;
    private readonly ReelTranslateService reelTranslateService;
    private readonly string publicBaseUrl;
    
    // AI dependencies
    private readonly ISpeechService speechService;
    
    private readonly ChatStateManager chatStateManager;
    
    private readonly ITelegramBotClient botClient;
    private readonly TelegramWorkingMessageService workingMessageService;
    private int isProcessing;

    public ChatService(long chatId,
        AudioExtractService audioExtractService,
        MediaDownloadService mediaDownloadService,
        TranslateService translateService,
        ReelTranslateService reelTranslateService,
        ISpeechService speechService,
        ReelDownloadService reelDownloadService,
        ITelegramBotClient botClient,
        TelegramOptions telegramOptions,
        TelegramWorkingMessageService workingMessageService)
    {
        this.chatId = chatId;
        this.audioExtractService = audioExtractService;
        this.mediaDownloadService = mediaDownloadService;
        this.translateService = translateService;
        this.speechService = speechService;
        this.reelDownloadService = reelDownloadService;
        this.reelTranslateService = reelTranslateService;
        this.botClient = botClient;
        this.workingMessageService = workingMessageService;
        publicBaseUrl = telegramOptions.PublicBaseUrl.TrimEnd('/');

        chatStateManager = new ChatStateManager();
    }
    
    public async Task ProcessUpdate(Update update)
    {
        if (update.Message == null)
            return;

        var msg = update.Message;

        if (Interlocked.CompareExchange(ref isProcessing, 1, 0) != 0)
        {
            await botClient.SendMessage(chatId, "⏰ Please wait..");
            return;
        }

        // Acknowledge the webhook promptly while retaining ownership of this chat's operation.
        _ = ProcessMessageAsync(msg);
    }

    private async Task ProcessMessageAsync(Message msg)
    {
        try
        {
            await workingMessageService.RunAsync(msg, () => HandleMessageAsync(msg));
        }
        catch (Exception exception)
        {
            Console.Error.WriteLine($"Error processing Telegram message in chat {chatId}: {exception}");
            try
            {
                await botClient.SendMessage(chatId, "🚫 Could not process your message. Please try again.");
            }
            catch (Exception notificationException)
            {
                Console.Error.WriteLine($"Could not send error notification: {notificationException}");
            }
        }
        finally
        {
            Interlocked.Exchange(ref isProcessing, 0);
        }
    }

    private async Task HandleMessageAsync(Message msg)
    {
        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");
        
        await botClient.SendChatAction(chatId, ChatAction.Typing);
        
        switch (msg.Type)
        {
            case MessageType.Voice:
                await ProcessVoiceMessage(msg.Voice!);
                break;
            case MessageType.VideoNote:
                await ProcessVideoNote(msg.VideoNote!);
                break;
            case MessageType.Text when msg.Text?.StartsWith('/') ?? false:
                await HandleSlashCommand(msg.Text);
                break;
            case MessageType.Text when Uri.TryCreate(msg.Text, UriKind.Absolute, out Uri? uri):
                await ProcessReelUrl(uri);
                break;
            case MessageType.Text when msg.Text is not null:
                await TranslateText(msg.Text);
                break;
        }
    }
    
    private async Task TranslateText(string sourceText)
    {
        string translation = await translateService.Translate(sourceText,
            chatStateManager.GetTargetLanguage(chatId));
        
        chatStateManager.SetLastMessage(chatId, sourceText);
        chatStateManager.SetLastTranslation(chatId, translation);
        
        await botClient.SendMessage(chatId, translation);
    }

    private async Task ProcessVoiceMessage(Voice voice)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await mediaDownloadService.DownloadAudio(voice);

        string transcript = await speechService.TranscribeFile(tempFilePath);
        DeleteFile(tempFilePath);
        
        await TranslateText(transcript);
    }
    
    private async Task ProcessVideoNote(VideoNote videoNote)
    {
        speechService.Timestamps = false;
        
        string tempFilePath = await mediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await audioExtractService.ExtractAudio(tempFilePath);
        
        string transcript = await speechService.TranscribeFile(tempAudioPath);
        DeleteFile(tempFilePath);
        DeleteFile(tempAudioPath);
        
        await TranslateText(transcript);
    }

    private async Task ProcessReelUrl(Uri uri)
    {
        // TODO handle arbitrary URL that is not supported by yt-dlp
        
        string? videoFile = await reelDownloadService.DownloadVideo(uri.AbsoluteUri);;
        
        // TODO most of this method's code is duplicated in Telegram and CLI apps - unify

        if (videoFile == null)
        {
            await SendReply("🚫 Error downloading video file.");
            return;    
        }
        
        speechService.Timestamps = true;
        string targetLanguage = chatStateManager.GetTargetLanguage(chatId);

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
            await SendReply("🚫 Error creating or converting subtitles.");
            return;
        }
        
        // TODO handle caching (Linear DEF-37)

        string response = $"{publicBaseUrl}/api/telegram/view?lang={targetLanguage}" +
            $"&v={Path.GetFileNameWithoutExtension(videoFile)}";
        
        await SendReply(response);
    }

    private async Task SendReply(string reply)
    {
        await botClient.SendMessage(chatId, reply);
    }

    private async Task<string> EnsureTranslationAsync()
    {
        string translation = chatStateManager.GetLastTranslation(chatId);
        if (string.IsNullOrEmpty(translation))
        {
            translation = await translateService.Translate(chatStateManager.GetLastMessage(chatId),
                chatStateManager.GetTargetLanguage(chatId));
            chatStateManager.SetLastTranslation(chatId, translation);
        }

        return translation;
    }
    
    private async Task HandleSlashCommand(string command)
    {
        if (!command.StartsWith('/'))
            return;
        
        string[] split = command[1..].Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        string lastMessage = chatStateManager.GetLastMessage(chatId);

        switch (split.Length == 0 ? string.Empty : split[0].ToLowerInvariant())
        {
            case "to" when split.Length == 2:
                chatStateManager.SetTargetLanguage(chatId, split[1]);
                await botClient.SendMessage(chatId, "👍");
                break;
            
            case "alt" when !string.IsNullOrEmpty(lastMessage):
                string alternative = await translateService.Reformulate(await EnsureTranslationAsync(),
                    chatStateManager.GetTargetLanguage(chatId));
                chatStateManager.SetLastReply(chatId, alternative);
                await botClient.SendMessage(chatId, alternative);
                break;
            
            case "speak" when !string.IsNullOrEmpty(lastMessage):
            {
                await EnsureTranslationAsync();
                var voiceMessage = await speechService.GenerateSpeech(chatStateManager.GetLastReply(chatId));
                using var stream = new MemoryStream(voiceMessage.ToArray());
                var inputFile = new InputFileStream(stream, fileName: "voice.ogg");
                await botClient.SendVoice(chatId, inputFile);
                break;
            }
            
            case "reel": // TODO accept just pure URLs without the /reel command
                break;

            case "alt":
            case "speak":
                await botClient.SendMessage(chatId, "Send a text or voice message to translate first.");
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
