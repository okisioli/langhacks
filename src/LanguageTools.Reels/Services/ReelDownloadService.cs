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
    
    public async Task<string?> DownloadVideo(string url)
    {
        string filename = DateTime.Now.Ticks.ToString();
        
        Console.WriteLine($"Downloading video from {url} as '{filename}'...");

        string workingDirectory = Constants.GetFullTempFolderPath();
        
        try
        {
            await ProcessHelper.Run("yt-dlp", $"-o \"{filename}\" {url}",
                workingDirectory, OnOutput, OnError);
        }
        catch (Exception)
        {
            return null;
        }

        Console.WriteLine("Download finished.");
        
        // TODO LATER don't guess, find out which format yt-dlp actually downloaded
        string mp4File = Path.Combine(workingDirectory, filename + ".mp4");
        string webmFile = Path.Combine(workingDirectory, filename + ".webm");
        string mkvFile = Path.Combine(workingDirectory, filename + ".mkv");
        
        if (File.Exists(mp4File))
            return mp4File;
        
        if (File.Exists(webmFile))
            return webmFile;
        
        if (File.Exists(mkvFile))
            return mkvFile;
        
        throw new FileNotFoundException("yt-dlp downloaded file in unexpected format and we don't know its extension. " +
            "Only MP4 or WEBM are currectly expected / assumed.");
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