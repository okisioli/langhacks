using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;
using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public class ChatServiceOpenAI : IChatService
{
    private readonly ChatClient client;
    private readonly string model;
    private readonly ILogger logger;

    public ChatServiceOpenAI(OpenAiOptions options, ILoggerFactory loggerFactory)
    {
        model = options.ChatModel;
        client = new ChatClient(model, options.ApiKey);
        logger = loggerFactory.CreateLogger<ChatServiceOpenAI>();
    }
    
    public async Task<string> Complete(string systemPrompt, string message)
    {
        logger.LogInformation("Sending {CharacterCount} characters to {Model}.", message.Length, model);
        var stopwatch = Stopwatch.StartNew();

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(message),
        ]);

        stopwatch.Stop();
        logger.LogInformation(
            "{Model} completed in {ElapsedSeconds:F1}s ({InputTokens} input, {OutputTokens} output tokens).",
            model, stopwatch.Elapsed.TotalSeconds, completion.Usage.InputTokenCount, completion.Usage.OutputTokenCount);

        return completion.Content.Last().Text;
    }
}
