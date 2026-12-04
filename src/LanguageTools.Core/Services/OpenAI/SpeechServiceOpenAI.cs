using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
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
        : this(apiKey, OpenAiOptions.DefaultTranscriptionModel, OpenAiOptions.DefaultTextToSpeechModel, systemPrompt)
    {
    }

    public SpeechServiceOpenAI(
        string apiKey,
        string transcriptionModel,
        string textToSpeechModel,
        string? systemPrompt = null)
    {
        this.systemPrompt = systemPrompt ?? string.Empty;
        
        speechToTextClient = new(transcriptionModel, apiKey);
        textToSpeechClient = new(textToSpeechModel, apiKey);
    }

    public async Task<string> TranscribeFile(string audioFilePath)
    {
        Console.WriteLine($"Uploading audio for transcription; timestamps? {Timestamps} ({new FileInfo(audioFilePath).Length / 1024:0.00} kB)...");
        
        var options = new AudioTranscriptionOptions
        { 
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
