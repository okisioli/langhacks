using котушки.Services.Interfaces;
using котушки.Services.OpenAI;

namespace котушки.Services;

public class LocalCachedContentService : ICachedContentService
{
    private readonly LocalMediaService mediaService;
    private readonly TranscribeService transcribeService;

    // Cached resources needed by user's browser - video and subtitle files
    private readonly string publicFolderPath;
    
    // Cached resources not needed in the browser - audio and transcripts
    private readonly string privateCachePath;

    public LocalCachedContentService(
        LocalMediaService mediaService,
        TranscribeService transcribeService,
        string publicFolderPath)
    {
        this.mediaService = mediaService;
        this.transcribeService = transcribeService;

        this.publicFolderPath = publicFolderPath;
        this.privateCachePath = Path.Combine(AppContext.BaseDirectory, "cache");

        if (!Directory.Exists(publicFolderPath))
            Directory.CreateDirectory(publicFolderPath);
        
        if (!Directory.Exists(privateCachePath))
            Directory.CreateDirectory(privateCachePath);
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
        return Path.Combine(publicFolderPath, $"{mediaId.Id}.mp4");
    }

    public string GetAudioUrl(MediaId mediaId)
    {
        return Path.Combine(privateCachePath, $"{mediaId.Id}_audio.mp4");
    }

    public async Task<string> GetTranscriptUrl(MediaId mediaId)
    {
        if (!File.Exists(GetPath()))
        {
            string transcript = await transcribeService.TranscribeFile(GetAudioUrl(mediaId));
            await File.WriteAllTextAsync(GetPath(), transcript);
        }
        
        return GetPath();
        
        string GetPath() => Path.Combine(privateCachePath, $"{mediaId.Id}.srt");
    }

    public Task<string> GetTranslationUrl(MediaId mediaId, string language)
    {
        var transcript = await GetTranscriptUrl();
    }
}