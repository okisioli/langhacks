using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services.Interfaces;

namespace LanguageTools.Reels.Services;

public class LocalCachedContentService : ICachedContentService
{
    // Cached resources needed by user's browser - video and subtitle files
    private readonly string publicFolderPath;
    
    // Cached resources not needed in the browser - audio and transcripts
    private readonly string privateCachePath;

    private readonly AudioExtractService audioExtractService;
    private readonly ReelDownloadService reelDownloadService;
    private readonly SpeechServiceOpenAI speechServiceOpenAi;
    private readonly TranslateService translateService;

    public LocalCachedContentService(
        AudioExtractService audioExtractService,
        ReelDownloadService reelDownloadService,
        SpeechServiceOpenAI speechServiceOpenAi,
        TranslateService translateService,
        string publicFolderPath)
    {
        this.audioExtractService = audioExtractService;
        this.reelDownloadService = reelDownloadService;
        this.speechServiceOpenAi = speechServiceOpenAi;
        this.translateService = translateService;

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
            string downloadedVideoPath = await reelDownloadService.DownloadVideo(mediaId.Url)
                ?? throw new InvalidOperationException("The video could not be downloaded.");

            if (File.Exists(cachedAudioPath))
            {
                // If for some reason we didn't have the video file cached,
                // but we do have audio, delete the audio file just in case - we'll extract it again
                File.Delete(cachedAudioPath);
            }
            
            string extractedAudioPath = await audioExtractService.ExtractAudio(downloadedVideoPath);
            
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
            string transcript = await speechServiceOpenAi.TranscribeFile(GetAudioUrl(mediaId));
            await File.WriteAllTextAsync(GetPath(), transcript);
        }
        
        return GetPath();
        
        string GetPath() => Path.Combine(privateCachePath, $"{mediaId.Id}.srt");
    }

    public async Task<string> GetTranslationUrl(MediaId mediaId, string language)
    {
        if (!File.Exists(GetPath()))
        {
            string transcript = await File.ReadAllTextAsync(await GetTranscriptUrl(mediaId));
            string translation = await translateService.Translate(transcript, language);
            await File.WriteAllTextAsync(GetPath(), translation);
        }
        
        return GetPath();
        
        string GetPath() => Path.Combine(privateCachePath, $"{mediaId.Id}.{language}.srt");
    }
}
