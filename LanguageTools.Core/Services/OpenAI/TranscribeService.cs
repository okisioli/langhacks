using OpenAI.Audio;

namespace LanguageTools.Core.Services.OpenAI;

public class TranscribeService
{
    private readonly string systemPrompt;
    private readonly AudioClient audioClient;

    public TranscribeService(string apiKey, string? systemPrompt = null)
    {
        this.systemPrompt = systemPrompt;
        audioClient = new(model: "whisper-1", apiKey);
    }

    public async Task<string> TranscribeFile(string audioFilePath)
    {
        var options = new AudioTranscriptionOptions
        {
            Prompt = systemPrompt,
            ResponseFormat = AudioTranscriptionFormat.Srt,
        };
        
        var result = await audioClient.TranscribeAudioAsync(audioFilePath, options);
        return result.Value.Text;
    }
}