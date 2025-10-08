using LanguageTools.Core.Services.Interfaces;
using OpenAI.Audio;

namespace LanguageTools.Core.Services.OpenAI;

public class SpeechServiceOpenAI : ISpeechService
{
    private readonly string? systemPrompt;
    private readonly AudioClient speechToTextClient;
    private readonly AudioClient textToSpeechClient;
    
    public bool Timestamps { get; set; }

    public SpeechServiceOpenAI(string apiKey, string? systemPrompt = null)
    {
        this.systemPrompt = systemPrompt ?? string.Empty;
        
        speechToTextClient = new(model: "whisper-1", apiKey);
        textToSpeechClient = new(model: "tts-1", apiKey);

        if (!Timestamps)
        {
            // If not in subtitle format, we can at least denote dialogue this way
            this.systemPrompt += Environment.NewLine +
                """
                If the audio sounds like a conversation between two or more people,
                please put each line of dialogue on a new line of text, starting with a dash character.   
                """;
        }
        else
        {
            this.systemPrompt += Environment.NewLine +
                 """
                 Please make sure the subtitle timestamps follow the dialog closely
                 and all the way to the end, without ending abruptly or starting to get out of sync.
                 Also please make the subtitle lines "reasonably readable" like a 
                 movie would have - not too long, and also not too short, flashing very briefly.
                 If the conversation flows too fast, you can skip shorter, repeated words
                 like "yeah, yeah", especially if used multiple times and the viewer already catches up on them.    
                 """;
        }

        this.systemPrompt += Constants.PROMPT_PROFANITY_OVERRIDE;
    }

    public async Task<string> TranscribeFile(string audioFilePath)
    {
        Console.WriteLine($"Uploading audio for transcription; timestamps? {Timestamps} ({new FileInfo(audioFilePath).Length / 1024:0.00} kB)...");
        
        var options = new AudioTranscriptionOptions
        {
            // TODO test system prompt - seemed to throw it off and seems to work (better) without it
            // TODO check if profanity is preserved without it
            Prompt = systemPrompt,

            ResponseFormat = Timestamps
                ? AudioTranscriptionFormat.Srt
                : AudioTranscriptionFormat.Text,
        };
        
        var result = await speechToTextClient.TranscribeAudioAsync(audioFilePath, options);
        Console.WriteLine("Transcription received:");
        Console.WriteLine(result.Value.Text);
        return result.Value.Text;
    }

    public async Task<BinaryData> GenerateSpeech(string text)
    {
        return await textToSpeechClient.GenerateSpeechAsync(text, GeneratedSpeechVoice.Echo);
    }
}