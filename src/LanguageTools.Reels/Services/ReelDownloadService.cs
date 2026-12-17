using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core;
using LanguageTools.Core.Services;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Reels.Services;

public class ReelDownloadService
{
    private readonly string outputDirectory;
    private readonly string temporaryDirectory;
    private readonly ILogger logger;
    
    public ReelDownloadService(string outputDirectory, ILoggerFactory loggerFactory, string? temporaryDirectory = null)
    {
        this.outputDirectory = outputDirectory;
        this.temporaryDirectory = temporaryDirectory ?? Constants.GetFullTempFolderPath();
        logger = loggerFactory.CreateLogger<ReelDownloadService>();
        
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);
    }
    
    public async Task<string?> DownloadVideo(string url, Action<ReelDownloadStatus>? reportProgress = null)
    {
        string filename = Guid.NewGuid().ToString("N");
        
        logger.LogInformation("Downloading video {VideoId}.", filename);

        Directory.CreateDirectory(temporaryDirectory);

        try
        {
            // Keep the URL as one literal argument; never interpret its contents as options.
            await ProcessHelper.Run("yt-dlp", string.Empty,
                temporaryDirectory, reportProgress is null ? null : OnOutput, OnError,
                argumentList: ["--no-playlist", "--recode-video", "mp4",
                    "-o", $"{filename}.%(ext)s", "--", url]);
        }
        catch (Exception)
        {
            // TODO IMPORTANT yt-dlp might crash if not updated (older than 90 auys)
            // or anny other "WARNING" output like
            /*
            WARNING: Your yt-dlp version (2025.10.22) is older than 90 days!
            It is strongly recommended to always use the latest version.
                Run "yt-dlp --update" or "yt-dlp -U" to update.
                To suppress this warning, add --no-update to your command/config.
            */
            return null;
        }

        logger.LogInformation("Download finished for video {VideoId}.", filename);

        string videoPath = Path.Combine(temporaryDirectory, $"{filename}.mp4");
        return File.Exists(videoPath) ? videoPath : null;

        void OnOutput(string message)
        {
            if (ReelDownloadStatus.Parse(message) is { } status)
                reportProgress?.Invoke(status);
        }
    }

    public async Task<string> SaveSubtitles(string fileName, string language, string subtitlesContent)
    {
        string outputPath = Path.Combine(outputDirectory, $"{NoExt(fileName)}.{language}.srt");
        await File.WriteAllTextAsync(outputPath, subtitlesContent);
        return outputPath;
    }

    public string Finalize(string fileName)
    {
        string destination = Path.Combine(outputDirectory, Path.GetFileName(fileName));
        string tempAudioFile = Path.Combine(temporaryDirectory, $"{NoExt(fileName)}_audio.mp4");
        
        if (File.Exists(destination))
            File.Delete(destination);

        File.Move(fileName, destination);
        File.Delete(tempAudioFile);
        return destination;
    }

    private void OnError(string message)
    {
        logger.LogWarning("yt-dlp: {Message}", message);
    }

    private static string NoExt(string fileName)
        => Path.GetFileNameWithoutExtension(fileName);
}
