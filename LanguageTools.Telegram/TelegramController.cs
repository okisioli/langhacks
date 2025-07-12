using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;

namespace LanguageTools.Telegram;

[ApiController]
[Route("api/telegram/webhook")]
public class TelegramWebhookController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Update update)
    {
        // Simple log (for local testing)
        Console.WriteLine($"Received update type: {update.Type}");

        if (update.Message != null)
        {
            Console.WriteLine($"Message from: {update.Message.From?.Username}");
            Console.WriteLine($"Text: {update.Message.Text}");
        }

        // Always return 200 OK so Telegram doesn’t retry
        return Ok();
    }
}