using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Services;
using Telegram.Bot.Types;

namespace LanguageTools.Telegram.Services;

public class TelegramService
{
    private readonly AudioExtractService audioExtractService;
    private readonly TelegramMediaDownloadService telegramMediaDownloadService;
    private readonly TranslateService translateService;
    private readonly ReelTranslateService reelTranslateService;
    private readonly ISpeechService speechService;
    private readonly ReelDownloadService reelDownloadService;

    private Dictionary<long, TelegramChatService> chatServices = new();
    
    public TelegramService(AudioExtractService audioExtractService,
        TelegramMediaDownloadService telegramMediaDownloadService,
        TranslateService translateService,
        ReelTranslateService reelTranslateService,
        ISpeechService speechService,
        ReelDownloadService reelDownloadService)
    {
        this.audioExtractService = audioExtractService;
        this.telegramMediaDownloadService = telegramMediaDownloadService;
        this.translateService = translateService;
        this.reelTranslateService = reelTranslateService;
        this.speechService = speechService;
        this.reelDownloadService = reelDownloadService;
    }

    public async Task PostUpdate(Update update)
    {
        if (update.Message?.Chat.Id is { } chatId)
        {
            if (!chatServices.ContainsKey(chatId))
            {
                chatServices[chatId] = new TelegramChatService(chatId, audioExtractService,
                    telegramMediaDownloadService, translateService, reelTranslateService,
                    speechService, reelDownloadService);
            }
            
            await chatServices[chatId].ProcessUpdate(update);
        }

        
    }
}