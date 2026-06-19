namespace LanguageTools.Reels.Services;

public enum ReelProcessingState
{
    Downloading,
    ExtractingAudio,
    Transcribing,
    Translating,
    Finalizing,
    Completed,
}
