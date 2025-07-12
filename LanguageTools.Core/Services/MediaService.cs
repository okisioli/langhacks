using System.Diagnostics;
using LanguageTools.Core.Services.Interfaces;

namespace LanguageTools.Core.Services;

public class MediaService : IMediaService
{
    public async Task ExtractAudio(string fileName, string? outputFileName = null)
    {
        if (string.IsNullOrEmpty(fileName))
            throw new ArgumentNullException(nameof(fileName));

        if (!File.Exists(fileName))
            throw new FileNotFoundException("Input media file not found", fileName);

        string directory = Path.GetDirectoryName(fileName)
            ?? throw new InvalidOperationException("Cannot determine directory path");
        
        // If outputFileName is provided, ensure we only use the filename part, not the full path
        string finalOutputFileName = outputFileName != null 
            ? Path.GetFileName(outputFileName)
            : $"{Path.GetFileNameWithoutExtension(fileName)}_audio.mp4";
            
        string outputPath = Path.Combine(directory, finalOutputFileName);

        // FFmpeg command to extract audio without reencoding
        // -vn: disable video
        // -acodec copy: copy audio codec without reencoding
        var startInfo = new ProcessStartInfo
        {
            FileName = "ffmpeg",
            Arguments = $"-i \"{fileName}\" -vn -acodec copy \"{outputPath}\"",
            RedirectStandardError = true,
            RedirectStandardOutput = true,
            UseShellExecute = false,
            CreateNoWindow = true
        };

        using var process = new Process { StartInfo = startInfo };
        process.Start();
        await process.WaitForExitAsync();

        if (process.ExitCode != 0)
        {
            string error = await process.StandardError.ReadToEndAsync();
            throw new InvalidOperationException($"FFmpeg failed to extract audio. Error: {error}");
        }

        if (!File.Exists(outputPath))
            throw new InvalidOperationException("Audio extraction completed but output file was not created");
    }
}
