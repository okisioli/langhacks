using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public abstract class TranslateServiceBase
{
    protected abstract string GetSystemPrompt(string targetLanguage);

    private string SystemPromptDetectLanguage =
        """
        You are given a piece of text and your goal is to detect its language.
        Please respond using only a single, two-letter ISO 639 language code.
        """;
    
    private readonly ChatClient client;

    public TranslateServiceBase(string apiKey)
    {
        client = new(model: "gpt-4o", apiKey);
    }
    
    public async Task<string> DetectLanguage(string text)
    {
        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(SystemPromptDetectLanguage),
            new UserChatMessage(text),
        ]);

        return completion.Content.Last().Text;
    }
    
    public async Task<string> Translate(string text, string targetLanguage)
    {
        string systemPrompt = GetSystemPrompt(targetLanguage);

        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(systemPrompt),
            new UserChatMessage(text),
        ]);

        return completion.Content.Last().Text;
    }
}