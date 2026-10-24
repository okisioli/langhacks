using System;
using System.Collections.Concurrent;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Services;
using LanguageTools.Server.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace LanguageTools.Server.Services.Telegram;

public class ChatServiceFactory
{
    private readonly IServiceProvider serviceProvider;
    private readonly ConcurrentDictionary<long, ChatService> chatServices = new();

    public ChatServiceFactory(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public ChatService GetChatService(long chatId)
    {
        return chatServices.GetOrAdd(chatId, CreateChatService);
    }
    
    private ChatService CreateChatService(long chatId)
    {
        return new ChatService(chatId,
            serviceProvider.GetRequiredService<AudioExtractService>(),
            serviceProvider.GetRequiredService<MediaDownloadService>(),
            serviceProvider.GetRequiredService<TranslateService>(),
            serviceProvider.GetRequiredService<ReelTranslateService>(),
            serviceProvider.GetRequiredService<ISpeechService>(),
            serviceProvider.GetRequiredService<ReelDownloadService>(),
            serviceProvider.GetRequiredService<ITelegramBotClient>(),
            serviceProvider.GetRequiredService<TelegramOptions>(),
            serviceProvider.GetRequiredService<TelegramWorkingMessageService>());
    }
}
