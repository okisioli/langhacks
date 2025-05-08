using System.Runtime.CompilerServices;
using OpenAI.Chat;

namespace котушки;

public class TranslateService
{
    private const string SystemPromptLatin =
        """
        You are given an audio transcription that is most likely either in Ukrainian or Russian.
        The transcription already has timestamps; it's in SRT format.
        Please rewrite the subtitles, which are in Cyrillic, word-by-word, but using strictly Latin alphabet,
        so people unfamiliar with Cyrillic characters can read them. Make sure to keep the timestamps intact.
        """;
    
    private readonly ChatClient client;

    public TranslateService()
    {
        client = new(model: "gpt-4o", Program.ApiKey);
    }

    public async Task<string> RewriteInLatin(string text)
    {
        ChatCompletion completion = await client.CompleteChatAsync(
        [
            new SystemChatMessage(SystemPromptLatin),
            new UserChatMessage(text),
        ]);

        return completion.Content.Last().Text;
    }
    
    public async Task<string> Translate(string text, string language)
    {
        await Task.CompletedTask;
        return string.Empty;
    }
}