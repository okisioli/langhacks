using System.Diagnostics;

namespace котушки.Services;

public class LocalMediaService
{
    private readonly string outputDirectory;
    
    public LocalMediaService(string outputDirectory)
    {
        this.outputDirectory = outputDirectory;
        
        if (!Directory.Exists(outputDirectory))
            Directory.CreateDirectory(outputDirectory);
        
        string workingDirectory = Path.Combine(Path.GetTempPath(), "Kotushky");
        
        if (!Directory.Exists(workingDirectory))
            Directory.CreateDirectory(workingDirectory);

        Directory.SetCurrentDirectory(workingDirectory);
    }
    
    public async Task<string> DownloadVideo(string url)
    {
        await RunProcess("yt-dlp", url);

        string newestFileName = Directory.EnumerateFiles(Directory.GetCurrentDirectory())
            .Select(filePath => new FileInfo(filePath))
            .OrderBy(fileInfo => fileInfo.CreationTime)
            .Last()
            .Name;

        return newestFileName;
    }

    public async Task<string> ExtractAudio(string fileName)
    {
        string tempOutputAudio = $"{NoExt(fileName)}_audio.mp4";

        if (File.Exists(tempOutputAudio))
            File.Delete(tempOutputAudio);

        string args = $"-i \"{fileName}\" -vn -acodec copy \"{tempOutputAudio}\"";
        await RunProcess("ffmpeg", args);

        return tempOutputAudio;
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

    private async Task RunProcess(string name, string args)
    {
        var process = new Process
        {
            StartInfo = new ProcessStartInfo
            {
                FileName = name,
                Arguments = args,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
                UseShellExecute = false,
                CreateNoWindow = true,
                WorkingDirectory = Directory.GetCurrentDirectory(),
            }
        };

        process.OutputDataReceived += (_, e) => { if (e.Data != null) Console.Out.WriteLine(e.Data); };
        process.ErrorDataReceived += (_, e) => { if (e.Data != null) Console.Error.WriteLine(e.Data); };

        process.Start();
        process.BeginOutputReadLine();
        process.BeginErrorReadLine();

        await process.WaitForExitAsync();
    }

    private string NoExt(string fileName) => Path.GetFileNameWithoutExtension(fileName);
}