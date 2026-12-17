using System.Threading.Tasks;
using LanguageTools.Server.Services.Telegram;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Telegram.Bot.Types;

namespace LanguageTools.Server.Endpoints;

internal static class TelegramEndpoints
{
    public static void MapTelegramWebhook(this WebApplication app)
    {
        app.MapPost("/api/telegram/webhook", OnUpdateReceived);
    }

    private static async Task<IResult> OnUpdateReceived(
        [FromBody] Update update,
        [FromServices] ChatServiceFactory chatFactory,
        ILoggerFactory loggerFactory)
    {
        ILogger logger = loggerFactory.CreateLogger(typeof(TelegramEndpoints));
        logger.LogDebug("Received Telegram update of type {UpdateType}.", update.Type);

        if (update.Message?.Chat.Id is { } chatId)
        {
            var chatService = chatFactory.GetChatService(chatId);
            await chatService.ProcessUpdate(update);
            // TODO add error handling
        }
        else
        {
            logger.LogWarning("Unexpected or invalid update received from Telegram; ignoring.");
        }

        return Results.Ok();
    }
}
