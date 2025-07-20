namespace LanguageTools.Core.Services.Interfaces;

public interface IWebMediaDownloadService
{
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
    Task<string> ExtractAudio(string fileName, string? outputFileName = null);
}