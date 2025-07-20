using LanguageTools.Core;
using LanguageTools.Core.Services;

namespace LanguageTools.Reels.Services;

public class ReelDownloadService
{
    private readonly string outputDirectory;
    
    public ReelDownloadService(string outputDirectory)
    {
        this.outputDirectory = outputDirectory;
        
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);
    }
    
    public async Task<string?> DownloadVideo(string url)
    {
        string filename = DateTime.Now.Ticks + ".mp4";
        
        Console.WriteLine($"Downloading video from {url} as '{filename}'...");

        string workingDirectory = Constants.GetFullTempFolderPath();
        
        try
        {
            await ProcessHelper.Run("yt-dlp", $"-o \"{filename}\" {url}", workingDirectory);
        }
        catch (Exception)
        {
            return null;
        }

        Console.WriteLine("Download finished.");
        
        return Path.Combine(workingDirectory, filename);
    }

    public async Task<string> SaveSubtitles(string fileName, string language, string subtitlesContent)
    {
        string outputPath = Path.Combine(outputDirectory, $"{NoExt(fileName)}.{language}.srt");
        await File.WriteAllTextAsync(outputPath, subtitlesContent);
        return outputPath;
    }

    public void Finalize(string fileName)
    {
        string destination = Path.Combine(outputDirectory, fileName);
        if (File.Exists(destination))
            File.Delete(destination);
        
        File.Move(fileName, destination);
        File.Delete($"{NoExt(fileName)}_audio.mp4");
    }

    private string NoExt(string fileName) => Path.GetFileNameWithoutExtension(fileName);
}