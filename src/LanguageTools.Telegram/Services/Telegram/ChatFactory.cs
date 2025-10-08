using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Services;
using Telegram.Bot.Types;

namespace LanguageTools.Telegram.Services.Telegram;

public class ChatFactory
{
    private readonly AudioExtractService audioExtractService;
    private readonly MediaDownloadService mediaDownloadService;
    private readonly TranslateService translateService;
    private readonly ReelTranslateService reelTranslateService;
    private readonly ISpeechService speechService;
    private readonly ReelDownloadService reelDownloadService;

    private Dictionary<long, ChatService> chatServices = new();
    
    public ChatFactory(AudioExtractService audioExtractService,
        MediaDownloadService mediaDownloadService,
        TranslateService translateService,
        ReelTranslateService reelTranslateService,
        ISpeechService speechService,
        ReelDownloadService reelDownloadService)
    {
        this.audioExtractService = audioExtractService;
        this.mediaDownloadService = mediaDownloadService;
        this.translateService = translateService;
        this.reelTranslateService = reelTranslateService;
        this.speechService = speechService;
        this.reelDownloadService = reelDownloadService;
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
            audioExtractService,
            mediaDownloadService,
            translateService,
            reelTranslateService,
            speechService,
            reelDownloadService);
    }
}