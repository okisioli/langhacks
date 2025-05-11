using котушки.Services.Interfaces;

namespace котушки.Services;

public class LocalCachedContentService : ICachedContentService
{
    private readonly LocalMediaService mediaService;
    private readonly string cacheFolderPath;

    public LocalCachedContentService(
        LocalMediaService mediaService,
        string cacheFolderPath)
    {
        this.mediaService = mediaService;
        this.cacheFolderPath = cacheFolderPath;
    }

    public async Task CheckIfMediaCached(MediaId mediaId)
    {
        string cachedVideoPath = GetVideoUrl(mediaId);
        string cachedAudioPath = GetAudioUrl(mediaId);
        
        if (!File.Exists(cachedVideoPath))
        {
            string downloadedVideoPath = await mediaService.DownloadVideo(mediaId.Url);

            if (File.Exists(cachedAudioPath))
            {
                // If for some reason we didn't have the video file cached,
                // but we do have audio, delete the audio file just in case - we'll extract it again
                File.Delete(cachedAudioPath);
            }
            
            string extractedAudioPath = await mediaService.ExtractAudio(downloadedVideoPath);
            
            File.Move(downloadedVideoPath, cachedVideoPath);
            File.Move(extractedAudioPath, cachedAudioPath);
        }
    }
    
    public string GetVideoUrl(MediaId mediaId)
    {
        return Path.Combine(cacheFolderPath, $"{mediaId.Id}.mp4");
    }

    public string GetAudioUrl(MediaId mediaId)
    {
        return Path.Combine(cacheFolderPath, $"{mediaId.Id}_audio.mp4");
    }

    public Task<string> GetTranscriptUrl(MediaId mediaId)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetTranslationUrl(MediaId mediaId, string language)
    {
        throw new NotImplementedException();
    }
}