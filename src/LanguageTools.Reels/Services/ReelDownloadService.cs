using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Core;
using LanguageTools.Core.Services;

namespace LanguageTools.Reels.Services;

public class ReelDownloadService
{
    private readonly string outputDirectory;
    
    public event EventHandler<ReelDownloadStatus>? DownloadProgress;
    
    public ReelDownloadService(string outputDirectory)
    {
        this.outputDirectory = outputDirectory;
        
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);
    }
    
    public async Task<string> DownloadVideo(string url)
    {
        string filename = DateTime.Now.Ticks.ToString();
        
        Console.WriteLine($"Downloading video from {url} as '{filename}'...");

        string workingDirectory = Constants.GetFullTempFolderPath();

        if (!Directory.Exists(workingDirectory))
            Directory.CreateDirectory(workingDirectory);

        try
        {
            string args = $"-o \"{filename}.%(ext)s\" {url}";            
            await ProcessHelper.Run("yt-dlp", args,
                workingDirectory, OnOutput, OnError);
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

        Console.WriteLine("Download finished.");

        return Directory.EnumerateFiles(workingDirectory, $"{filename}.*").First();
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
        string tempAudioFile = Path.Combine(Constants.GetFullTempFolderPath(), $"{NoExt(fileName)}_audio.mp4");
        
        if (File.Exists(destination))
            File.Delete(destination);

        File.Move(fileName, destination);
        File.Delete(tempAudioFile);
        return destination;
    }

    private void OnOutput(string message)
    {
        if (ReelDownloadStatus.Parse(message) is { } status)
            DownloadProgress?.Invoke(this, status);
    }

    private static void OnError(string message)
    {
        Console.WriteLine($"ERROR while downloading: {message}");
    }

    private static string NoExt(string fileName)
        => Path.GetFileNameWithoutExtension(fileName);
}
