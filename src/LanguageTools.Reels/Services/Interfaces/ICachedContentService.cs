using System.Threading.Tasks;

namespace LanguageTools.Reels.Services.Interfaces;

public interface ICachedContentService
{
    Task CheckIfMediaCached(MediaId mediaId);
    
    string GetVideoUrl(MediaId mediaId);

    string GetAudioUrl(MediaId mediaId);

    Task<string> GetTranscriptUrl(MediaId mediaId);

    Task<string> GetTranslationUrl(MediaId mediaId, string language);
}