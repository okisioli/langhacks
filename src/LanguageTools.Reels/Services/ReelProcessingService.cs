using System;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Reels.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace LanguageTools.Reels.Services;

public sealed class ReelProcessingService(
    AudioExtractService audioExtractService,
    ReelDownloadService downloadService,
    ISpeechService speechService,
    [FromKeyedServices(ReelServiceCollectionExtensions.LanguageDetection)] TranslateService languageDetectionService,
    ReelTranslateService reelTranslateService,
    LatinRewriteService latinRewriteService)
{
    private const string PrimarySubtitlesSuffix = "00";

    public ReelProcessingOperation CreateOperation(string url) => new(url, this);

    public Task<string> ProcessAsync(string url) => CreateOperation(url).RunAsync();

    internal async Task<string> ProcessAsync(ReelProcessingOperation operation)
    {
        operation.ReportState(ReelProcessingState.Downloading);
        string videoFile = await downloadService.DownloadVideo(operation.Url, operation.ReportDownloadProgress)
            ?? throw new InvalidOperationException("The video could not be downloaded.");

        operation.ReportState(ReelProcessingState.ExtractingAudio);
        string audioFile = await audioExtractService.ExtractAudio(videoFile);

        operation.ReportState(ReelProcessingState.Transcribing);
        string transcript = await speechService.TranscribeFile(audioFile, timestamps: true);

        operation.ReportState(ReelProcessingState.Translating);
        await Task.WhenAll(
            SaveOriginalSubtitlesAsync(videoFile, transcript),
            SaveTranslationAsync(videoFile, transcript, "English", "en"),
            SaveTranslationAsync(videoFile, transcript, "Czech", "cz"));

        operation.ReportState(ReelProcessingState.Finalizing);
        string outputFile = downloadService.Finalize(videoFile);
        operation.ReportState(ReelProcessingState.Completed);
        return outputFile;
    }

    private async Task SaveOriginalSubtitlesAsync(string videoFile, string transcript)
    {
        string detectedLanguage = await languageDetectionService.DetectLanguage(transcript);
        await downloadService.SaveSubtitles(videoFile, detectedLanguage, transcript);

        if (latinRewriteService.CanRewrite(detectedLanguage))
        {
            string rewritten = await latinRewriteService.RewriteInLatin(transcript, detectedLanguage);
            await downloadService.SaveSubtitles(videoFile, PrimarySubtitlesSuffix, rewritten);
        }
    }

    private async Task SaveTranslationAsync(
        string videoFile,
        string transcript,
        string language,
        string suffix)
    {
        string translation = await reelTranslateService.TranslateReel(transcript, language);
        await downloadService.SaveSubtitles(videoFile, suffix, translation);
    }
}
