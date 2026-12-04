using System;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services.Interfaces;
using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public class ChatServiceOpenAI : IChatService
{
    public const string DefaultModel = OpenAiOptions.DefaultChatModel;

    private readonly ChatClient client;
    private readonly string model;

    public ChatServiceOpenAI(string apiKey, string model = DefaultModel)
    {
        this.model = model;
        client = new ChatClient(model, apiKey);
    }
    
    public async Task<string> Complete(string systemPrompt, string message)
    {
        Console.WriteLine($"Sending {message.Length:N0} characters to {model}...");
        var stopwatch = Stopwatch.StartNew();

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(message),
        ]);

        stopwatch.Stop();
        Console.WriteLine(
            $"{model} completed in {stopwatch.Elapsed.TotalSeconds:N1}s " +
            $"({completion.Usage.InputTokenCount:N0} input, " +
            $"{completion.Usage.OutputTokenCount:N0} output tokens).");

        return completion.Content.Last().Text;
    }
}
