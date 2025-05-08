using System.Diagnostics;
using OpenAI.Audio;

namespace котушки;

public class TranscribeService
{
    private const string DefaultPrompt =
        """
        You are transcribing audio from an Instagram reel or similar short-form content.
        The language is most likely either Ukrainian or Russian.
        The content of the reel might be a meme or a joke, or it might be something serious,
        for example, regarding the war in Ukraine.
        For that reason, please don't shy away from any profanity
        or potentially "questionable" opinions or statements,
        as all of this context is crucial for the user to understand the content.  
        """;
    
    private readonly AudioClient audioClient;

    public TranscribeService()
    {
        string apiKey = Environment.GetEnvironmentVariable("DEV_APIKEY_OPENAI_SANDBOX");

        if (apiKey == null)
        {
            throw new InvalidOperationException("API key not present in environment variables.");
        }
        
        audioClient = new(model: "whisper-1", apiKey: apiKey);
    }

    public async Task<string> TranscribeFile(string audioFilePath)
    {
        var result = await audioClient.TranscribeAudioAsync(audioFilePath, new AudioTranscriptionOptions()
        {
            Prompt = DefaultPrompt,
            ResponseFormat = AudioTranscriptionFormat.Srt,
        });

        Console.WriteLine($"Detected language: {result.Value.Language}");
        return result.Value.Text;
    }
}