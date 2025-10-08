using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Services;
using Telegram.Bot.Types;

namespace LanguageTools.Telegram.Services.Telegram;

public class ChatFactory
{
    private readonly IServiceProvider serviceProvider;
    private readonly Dictionary<long, ChatService> chatServices = new();

    public ChatFactory(IServiceProvider serviceProvider)
    {
        this.serviceProvider = serviceProvider;
    }

    public async Task PostUpdate(Update update)
    {
        if (update.Message?.Chat.Id is { } chatId)
        {
            CreateChatService(chatId);

            await chatServices[chatId].ProcessUpdate(update);
        }
    }
    
    private void CreateChatService(long chatId)
    {
        chatServices[chatId] = new ChatService(chatId,
            serviceProvider.GetRequiredService<AudioExtractService>(),
            serviceProvider.GetRequiredService<MediaDownloadService>(),
            serviceProvider.GetRequiredService<TranslateService>(),
            serviceProvider.GetRequiredService<ReelTranslateService>(),
            serviceProvider.GetRequiredService<ISpeechService>(),
            serviceProvider.GetRequiredService<ReelDownloadService>());
    }
}