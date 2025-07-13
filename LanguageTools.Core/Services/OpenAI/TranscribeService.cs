using OpenAI.Audio;

namespace LanguageTools.Core.Services.OpenAI;

public class TranscribeService
{
    private readonly string? systemPrompt;
    private readonly AudioClient speechToTextClient;
    private readonly AudioClient textToSpeechClient;
    
    public bool Timestamps { get; set; }

    public TranscribeService(string apiKey, string? systemPrompt = null)
    {
        this.systemPrompt = systemPrompt;
        speechToTextClient = new(model: "whisper-1", apiKey);
        textToSpeechClient = new(model: "tts-1", apiKey);
    }

    public async Task<string> TranscribeFile(string audioFilePath)
    {
        var options = new AudioTranscriptionOptions
        {
            Prompt = systemPrompt,
            ResponseFormat = Timestamps
                ? AudioTranscriptionFormat.Srt
                : AudioTranscriptionFormat.Text,
        };
        
        var result = await speechToTextClient.TranscribeAudioAsync(audioFilePath, options);
        return result.Value.Text;
    }

    public async Task<BinaryData> GenerateSpeech(string text)
    {
        return await textToSpeechClient.GenerateSpeechAsync(text, GeneratedSpeechVoice.Echo);
    }
}