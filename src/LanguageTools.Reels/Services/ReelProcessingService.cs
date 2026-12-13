using System;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Reels.Services;

public sealed class ReelProcessingService(string outputPath, string apiKey, IPromptProvider prompts)
{
    private const string PrimarySubtitlesSuffix = "00";

    public ReelProcessingOperation CreateOperation(string url) => new(url, this);

    public Task<string> ProcessAsync(string url) => CreateOperation(url).RunAsync();

    internal async Task<string> ProcessAsync(ReelProcessingOperation operation)
    {
        var mediaService = new AudioExtractService();
        var localMediaService = new ReelDownloadService(outputPath);
        localMediaService.DownloadProgress += (_, status) => operation.ReportDownloadProgress(status);

        operation.ReportState(ReelProcessingState.Downloading);
        string videoFile = await localMediaService.DownloadVideo(operation.Url)
            ?? throw new InvalidOperationException("The video could not be downloaded.");

        operation.ReportState(ReelProcessingState.ExtractingAudio);
        string audioFile = await mediaService.ExtractAudio(videoFile);

        operation.ReportState(ReelProcessingState.Transcribing);
        var transcriber = new SpeechServiceOpenAI(apiKey) { Timestamps = true };
        string transcript = await transcriber.TranscribeFile(audioFile);

        var languageDetectionService = new TranslateService(
            new ChatServiceOpenAI(apiKey, "gpt-4.1-nano"), prompts);
        var translationService = new TranslateService(
            new ChatServiceOpenAI(apiKey, "gpt-4.1-mini"), prompts);
        var reelTranslator = new ReelTranslateService(translationService, prompts);

        operation.ReportState(ReelProcessingState.Translating);
        await Task.WhenAll(
            SaveOriginalSubtitlesAsync(localMediaService, languageDetectionService, videoFile, transcript),
            SaveTranslationAsync(localMediaService, reelTranslator, videoFile, transcript, "English", "en"),
            SaveTranslationAsync(localMediaService, reelTranslator, videoFile, transcript, "Czech", "cz"));

        operation.ReportState(ReelProcessingState.Finalizing);
        string outputFile = localMediaService.Finalize(videoFile);
        operation.ReportState(ReelProcessingState.Completed);
        return outputFile;
    }

    private static async Task SaveOriginalSubtitlesAsync(
        ReelDownloadService downloadService,
        TranslateService translateService,
        string videoFile,
        string transcript)
    {
        string detectedLanguage = await translateService.DetectLanguage(transcript);
        await downloadService.SaveSubtitles(videoFile, detectedLanguage, transcript);

        var rewriteService = new LatinRewriteService();
        if (rewriteService.CanRewrite(detectedLanguage))
        {
            string rewritten = await rewriteService.RewriteInLatin(transcript, detectedLanguage);
            await downloadService.SaveSubtitles(videoFile, PrimarySubtitlesSuffix, rewritten);
        }
    }

    private static async Task SaveTranslationAsync(
        ReelDownloadService downloadService,
        ReelTranslateService translateService,
        string videoFile,
        string transcript,
        string language,
        string suffix)
    {
        string translation = await translateService.TranslateReel(transcript, language);
        await downloadService.SaveSubtitles(videoFile, suffix, translation);
    }
}
