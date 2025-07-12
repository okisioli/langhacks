using OpenAI.Audio;

namespace котушки.Services.OpenAI;

public class TranscribeService
{
    private readonly string systemPrompt;
    private readonly AudioClient audioClient;

    public TranscribeService(string systemPrompt)
    {
        this.systemPrompt = systemPrompt;
        audioClient = new(model: "whisper-1", apiKey: Program.ApiKey);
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