using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Server.Configuration;
using Microsoft.Extensions.Logging;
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
    private readonly TelegramWorkingMessageService workingMessageService;
    private readonly ILogger<ChatService> logger;
    private int isProcessing;

    public ChatService(long chatId,
        AudioExtractService audioExtractService,
        MediaDownloadService mediaDownloadService,
        TranslateService translateService,
        ISpeechService speechService,
        ReelSubmissionService reelSubmissionService,
        ITelegramBotClient botClient,
        ServerOptions serverOptions,
        TelegramWorkingMessageService workingMessageService,
        ILoggerFactory loggerFactory)
    {
        this.chatId = chatId;
        this.audioExtractService = audioExtractService;
        this.mediaDownloadService = mediaDownloadService;
        this.translateService = translateService;
        this.speechService = speechService;
        this.reelSubmissionService = reelSubmissionService;
        this.botClient = botClient;
        this.workingMessageService = workingMessageService;
        logger = loggerFactory.CreateLogger<ChatService>();
        publicBaseUrl = serverOptions.PublicBaseUrl;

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
            if (GetReelUri(msg.Text) is { } reelUri)
                await ProcessReelUrl(msg, reelUri);
            else if (msg.Text is { } command && command.StartsWith('/'))
                await HandleSlashCommand(msg, command);
            else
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
            case MessageType.Text when Uri.TryCreate(msg.Text, UriKind.Absolute, out _):
                await botClient.SendMessage(chatId, "To translate a reel, use /reel followed by its URL: /reel https://example.com/video");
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
        logger.LogInformation("Voice message translation started for {DurationSeconds} seconds of audio.", voice.Duration);

        string tempFilePath = await mediaDownloadService.DownloadAudio(voice);

        string transcript = await speechService.TranscribeFile(tempFilePath);
        DeleteFile(tempFilePath);
        
        await TranslateText(transcript);
    }
    
    private async Task ProcessVideoNote(VideoNote videoNote)
    {
        
        string tempFilePath = await mediaDownloadService.DownloadVideo(videoNote);
        string tempAudioPath = await audioExtractService.ExtractAudio(tempFilePath);
        
        string transcript = await speechService.TranscribeFile(tempAudioPath);
        DeleteFile(tempFilePath);
        DeleteFile(tempAudioPath);
        
        await TranslateText(transcript);
    }

    private async Task ProcessReelUrl(Message request, Uri uri)
    {
        var job = new ReelJob();
        await workingMessageService.RunAsync(request,
            () => reelSubmissionService.RunAsync(job, uri.AbsoluteUri, chatStateManager.GetTargetLanguage(chatId)),
            () => job.Snapshot.ProgressMessage);

        ReelJobSnapshot finished = await job.Completion;
        string reply = finished.Result is { } translation
            ? translation.GetPlayerUrl(publicBaseUrl)
            : $"🚫 {finished.Error}";
        await botClient.SendMessage(chatId, reply,
            replyParameters: new ReplyParameters { MessageId = request.Id, AllowSendingWithoutReply = true });
    }

    private static Uri? GetReelUri(string? text)
    {
        if (text is null || !text.StartsWith('/'))
            return null;

        string[] command = SplitCommand(text);
        return command.Length == 2 && command[0].Equals("reel", StringComparison.OrdinalIgnoreCase)
            && Uri.TryCreate(command[1], UriKind.Absolute, out Uri? uri)
            && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
    }

    private static string[] SplitCommand(string command) =>
        command[1..].Split(' ', 2, StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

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
    
    private async Task HandleSlashCommand(Message msg, string command)
    {
        Console.WriteLine($"From: {msg.From?.Username}");
        Console.WriteLine($"Text: {msg.Text}");

        string[] split = SplitCommand(command);
        string lastMessage = chatStateManager.GetLastMessage(chatId);

        // Commands opt into the working message where they start long-running work.
        switch (split.Length == 0 ? string.Empty : split[0].ToLowerInvariant())
        {
            case "to" when split.Length == 2:
                chatStateManager.SetTargetLanguage(chatId, split[1]);
                await botClient.SendMessage(chatId, "👍");
                break;
            
            case "alt" when !string.IsNullOrEmpty(lastMessage):
                await workingMessageService.RunAsync(msg, async () =>
                {
                    string alternative = await translateService.Reformulate(await EnsureTranslationAsync(),
                        chatStateManager.GetTargetLanguage(chatId));
                    chatStateManager.SetLastReply(chatId, alternative);
                    await botClient.SendMessage(chatId, alternative);
                });
                break;
            
            case "speak" when !string.IsNullOrEmpty(lastMessage):
                await workingMessageService.RunAsync(msg, async () =>
                {
                    await EnsureTranslationAsync();
                    var voiceMessage = await speechService.GenerateSpeech(chatStateManager.GetLastReply(chatId));
                    using var stream = new MemoryStream(voiceMessage.ToArray());
                    var inputFile = new InputFileStream(stream, fileName: "voice.ogg");
                    await botClient.SendVoice(chatId, inputFile);
                });
                break;
            
            case "reel":
                await botClient.SendMessage(chatId, "Use /reel followed by a valid HTTP or HTTPS URL: /reel https://example.com/video");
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
