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
    
    public event Action<ReelDownloadStatus> DownloadProgress;
    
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
        
        try
        {
            string args = $"-o \"{filename}.%(ext)s\" {url}";            
            await ProcessHelper.Run("yt-dlp", args,
                workingDirectory, OnOutput, OnError);
        }
        catch (Exception)
        {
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

    public void Finalize(string fileName)
    {
        string destination = Path.Combine(outputDirectory, Path.GetFileName(fileName));
        string tempAudioFile = Path.Combine(Constants.GetFullTempFolderPath(), $"{NoExt(fileName)}_audio.mp4");
        
        if (File.Exists(destination))
            File.Delete(destination);

        File.Move(fileName, destination);
        File.Delete(tempAudioFile);
    }

    private void OnOutput(string message)
    {
        if (ReelDownloadStatus.Parse(message) is { } status)
            DownloadProgress?.Invoke(status);
    }

    private static void OnError(string message)
    {
        Console.WriteLine($"ERROR while downloading: {message}");
    }

    private static string NoExt(string fileName)
        => Path.GetFileNameWithoutExtension(fileName);
}