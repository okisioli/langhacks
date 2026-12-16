using System;
using System.Collections.Concurrent;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Server.Configuration;
using Microsoft.Extensions.Logging;
using Telegram.Bot;

namespace LanguageTools.Server.Services.Telegram;

public class ChatServiceFactory(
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
    private readonly ConcurrentDictionary<long, ChatService> chatServices = new();

    public ChatService GetChatService(long chatId)
    {
        return chatServices.GetOrAdd(chatId, CreateChatService);
    }
    
    private ChatService CreateChatService(long chatId)
    {
        return new ChatService(chatId,
            audioExtractService, mediaDownloadService, translateService, speechService,
            reelSubmissionService, botClient, serverOptions, workingMessageService, loggerFactory);
    }
}
