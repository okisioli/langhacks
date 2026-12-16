using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Core.Services;

/// <summary>
/// Uses FFmpeg to losslessly extract audio from a media file
/// (no recompression or codec change occurs; just a de-mux).
/// </summary>
/// <param name="fileName">
/// Path to a media file.
/// </param>
/// <param name="outputFileName">
/// Optional output file name; not a full path.
/// If omitted, the name would match the input file name with '_audio' appended.
/// If full path is provided, it is stripped and only the file name is respecte.
/// Its location will remain the same as the input video.
/// </param>
/// <returns>
/// Full path to the extracted audio file.
/// </returns>
public class AudioExtractService(ILoggerFactory loggerFactory)
{
    private readonly ILogger logger = loggerFactory.CreateLogger<AudioExtractService>();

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
        
        logger.LogDebug("Extracting audio to {OutputPath}.", outputPath);
        await ProcessHelper.Run("ffmpeg", arguments, directory);

        if (!File.Exists(outputPath))
            throw new InvalidOperationException("Audio extraction completed but output file was not created");

        return outputPath;
    }

    public async Task<bool> ConvertSubtitles(string fullSubtitlePath)
    {
        string? workingDir = Path.GetDirectoryName(fullSubtitlePath);
        string subtitlesName = Path.GetFileNameWithoutExtension(fullSubtitlePath);
        
        try
        {
            await ProcessHelper.Run("ffmpeg", $"-i {subtitlesName}.srt {subtitlesName}.vtt", workingDir);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error converting subtitles.");
            return false;
        }

        File.Delete(fullSubtitlePath);
        return true;
    }
}
