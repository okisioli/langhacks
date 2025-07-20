using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public abstract class ChatCompleteServiceBase(string apiKey)
{
    private readonly ChatClient client = new(model: "gpt-4o", apiKey);
    
    protected async Task<string> Complete(string systemPrompt, string prompt)
    {
        Console.WriteLine($"System prompt set to:");
        Console.WriteLine(systemPrompt);
        Console.WriteLine($"Sending user prompt:");
        Console.WriteLine(prompt);

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(prompt),
        ]);

        return completion.Content.Last().Text;
    }
}