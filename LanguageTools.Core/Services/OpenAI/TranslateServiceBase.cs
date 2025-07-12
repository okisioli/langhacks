using OpenAI.Chat;

namespace LanguageTools.Core.Services.OpenAI;

public abstract class TranslateServiceBase
{
    private const string SystemPromptLatin =
        """
        You are given an audio transcription that is most likely either in Ukrainian or Russian.
        The transcription already has timestamps; it's in SRT format.
        Please rewrite the subtitles, which are in Cyrillic, word-by-word, but using strictly Latin alphabet,
        so people unfamiliar with Cyrillic characters can read them. Make sure to keep the timestamps intact.
        """;

    protected abstract string GetSystemPrompt(string targetLanguage);

    private string SystemPromptDetectLanguage =
        """
        You are given an audio transcript and your goal is to detect its language.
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