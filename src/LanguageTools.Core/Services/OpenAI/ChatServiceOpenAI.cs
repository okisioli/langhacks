using System;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Core.Services.Interfaces;
using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public class ChatServiceOpenAI : IChatService
{
    public const string DefaultModel = "gpt-4.1-mini";

    private readonly ChatClient client;

    public ChatServiceOpenAI(string apiKey, string model = DefaultModel)
    {
        client = new ChatClient(model, apiKey);
    }
    
    public async Task<string> Complete(string systemPrompt, string message)
    {
        Console.WriteLine($"System prompt set to:");
        Console.WriteLine(systemPrompt);
        Console.WriteLine($"Sending user message:");
        Console.WriteLine(message);

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(message),
        ]);

        return completion.Content.Last().Text;
    }
}
