using System;
using System.Threading.Tasks;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;

namespace LanguageTools.Reels.Services;

public sealed class ReelProcessingService(string outputPath, string apiKey)
{
    private const string PrimarySubtitlesSuffix = "00";

    public async Task<string> ProcessAsync(string url)
    {
        var mediaService = new AudioExtractService();
        var localMediaService = new ReelDownloadService(outputPath);

        string videoFile = await localMediaService.DownloadVideo(url)
            ?? throw new InvalidOperationException("The video could not be downloaded.");
        string audioFile = await mediaService.ExtractAudio(videoFile);

        var transcriber = new SpeechServiceOpenAI(apiKey) { Timestamps = true };
        string transcript = await transcriber.TranscribeFile(audioFile);

        var chatService = new ChatServiceOpenAI(apiKey);
        var translateService = new TranslateService(chatService);
        var reelTranslator = new ReelTranslateService(translateService);

        await Task.WhenAll(
            SaveOriginalSubtitlesAsync(localMediaService, translateService, videoFile, transcript),
            SaveTranslationAsync(localMediaService, reelTranslator, videoFile, transcript, "English", "en"),
            SaveTranslationAsync(localMediaService, reelTranslator, videoFile, transcript, "Czech", "cz"));

        return localMediaService.Finalize(videoFile);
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
