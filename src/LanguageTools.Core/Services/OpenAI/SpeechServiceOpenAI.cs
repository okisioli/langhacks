using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services.Interfaces;
using Microsoft.Extensions.Logging;
using OpenAI.Audio;

namespace LanguageTools.Core.Services.OpenAI;

public class SpeechServiceOpenAI : ISpeechService
{
    private readonly AudioClient speechToTextClient;
    private readonly AudioClient textToSpeechClient;
    private readonly ILogger logger;

    public SpeechServiceOpenAI(OpenAiOptions options, ILoggerFactory loggerFactory)
    {
        speechToTextClient = new(options.TranscriptionModel, options.ApiKey);
        textToSpeechClient = new(options.TextToSpeechModel, options.ApiKey);
        logger = loggerFactory.CreateLogger<SpeechServiceOpenAI>();
    }

    public async Task<string> TranscribeFile(string audioFilePath, bool timestamps = false)
    {
        logger.LogInformation("Uploading {AudioSizeBytes} bytes for transcription. Timestamps: {Timestamps}.",
            new FileInfo(audioFilePath).Length, timestamps);
        
        var options = new AudioTranscriptionOptions
        { 
            ResponseFormat = timestamps
                ? AudioTranscriptionFormat.Srt
                : AudioTranscriptionFormat.Text,
        };
        
        var result = await speechToTextClient.TranscribeAudioAsync(audioFilePath, options);
        logger.LogInformation("Transcription received.");
        return result.Value.Text;
    }

    public async Task<BinaryData> GenerateSpeech(string text)
    {
        return await textToSpeechClient.GenerateSpeechAsync(text, GeneratedSpeechVoice.Echo);
    }
}
