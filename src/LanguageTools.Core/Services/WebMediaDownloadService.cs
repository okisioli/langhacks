using System.Diagnostics;
using LanguageTools.Core.Services.Interfaces;

namespace LanguageTools.Core.Services;

public class WebMediaDownloadService : IWebMediaDownloadService
{
    public async Task<string> ExtractAudio(string fileName, string? outputFileName = null)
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
        
        // FFmpeg could ask about overwriting, which would block
        if (File.Exists(outputPath))
            File.Delete(outputPath);

        // FFmpeg command to extract audio without reencoding
        // -vn: disable video
        // -acodec copy: copy audio codec without reencoding
        string arguments = $"-i \"{fileName}\" -vn -acodec copy \"{outputPath}\"";
        
        Debug.WriteLine("Extracting audio...");
        await ProcessHelper.Run("ffmpeg", arguments);

        if (!File.Exists(outputPath))
            throw new InvalidOperationException("Audio extraction completed but output file was not created");

        return outputPath;
    }
}
