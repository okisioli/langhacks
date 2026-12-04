namespace LanguageTools.Core.Configuration;

public sealed class OpenAiOptions
{
    public const string SectionName = "OpenAI";
    public const string DefaultChatModel = "gpt-4.1-mini";
    public const string DefaultTranscriptionModel = "whisper-1";
    public const string DefaultTextToSpeechModel = "tts-1";

    public string ApiKey { get; init; } = string.Empty;
    public string ChatModel { get; init; } = DefaultChatModel;
    public string TranscriptionModel { get; init; } = DefaultTranscriptionModel;
    public string TextToSpeechModel { get; init; } = DefaultTextToSpeechModel;
}
