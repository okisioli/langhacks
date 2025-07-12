using System.Diagnostics;
using LanguageTools.Core.Services;

namespace котушки.Services;

public class ReelDownloadService
{
    private readonly string outputDirectory;
    private readonly string workingDirectory;
    
    public ReelDownloadService(string outputDirectory)
    {
        this.outputDirectory = outputDirectory;
        
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);
        
        workingDirectory = Path.Combine(Path.GetTempPath(), "Kotushky");
        
        if (!Directory.Exists(workingDirectory))
            Directory.CreateDirectory(workingDirectory);
    }
    
    public async Task<string> DownloadVideo(string url)
    {
        string filename = DateTime.Now.ToShortDateString() + "_" + DateTime.Now.ToShortTimeString() + ".mp4";
        
        await ProcessHelper.Run("yt-dlp", $"-o \"{filename}\" {url}");
        
        return filename;
    }

    public async Task SaveSubtitles(string fileName, string language, string subtitlesContent)
    {
        string outputPath = Path.Combine(outputDirectory, $"{NoExt(fileName)}.{language}.srt");
        await File.WriteAllTextAsync(outputPath, subtitlesContent);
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