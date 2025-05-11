namespace котушки.Services.Interfaces;

public interface ICachedContentService
{
    Task<string> GetVideoUrl(MediaId mediaId);

    Task<string> GetAudioUrl(MediaId mediaId);

    Task<string> GetTranscriptUrl(MediaId mediaId);

    Task<string> GetTranslationUrl(MediaId mediaId);
}