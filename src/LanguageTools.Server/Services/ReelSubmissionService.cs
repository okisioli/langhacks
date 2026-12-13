using System;
using System.IO;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Microsoft.Extensions.Logging;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Server.Services;

public sealed class ReelSubmissionService(
    OpenAiOptions options,
    AudioExtractService audioExtractService,
    ReelTranslateService translateService,
    ReelDownloadService downloadService,
    IPromptProvider prompts,
    ILogger<ReelSubmissionService> logger)
{
    private const string FailureMessage =
        "We couldn't process this reel. Check that the link is public and downloadable, then try again.";

    public async Task RunAsync(ReelJob job, string url, string language)
    {
        try
        {
            ReelTranslation result = await TranslateAsync(job, url, language);
            job.Update(new(ReelJobStage.Completed, Result: result));
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Reel job {JobId} failed during {Stage}.", job.Id, job.Snapshot.Stage);
            job.Update(new(ReelJobStage.Failed, Error: FailureMessage));
        }
    }

    private async Task<ReelTranslation> TranslateAsync(ReelJob job, string url, string language)
    {
        string? videoFile = null;
        string? audioFile = null;
        string? subtitlesFile = null;
        string? convertedSubtitlesFile = null;

        try
        {
            job.Update(new(ReelJobStage.Downloading));
            videoFile = await downloadService.DownloadVideo(url)
                ?? throw new InvalidOperationException("The video could not be downloaded.");
            job.Update(new(ReelJobStage.ExtractingAudio));
            audioFile = await audioExtractService.ExtractAudio(videoFile);

            job.Update(new(ReelJobStage.Transcribing));
            // Timestamp options belong to this operation, not the bot's shared speech client.
            var speechService = new SpeechServiceOpenAI(
                options.ApiKey,
                options.TranscriptionModel,
                options.TextToSpeechModel,
                prompts.Get(LanguagePrompts.ReelTranscription))
            {
                Timestamps = true
            };
            string transcript = await speechService.TranscribeFile(audioFile);
            job.Update(new(ReelJobStage.Translating));
            string translation = await translateService.TranslateReel(transcript, language);

            // User-entered language names must never become filesystem paths.
            subtitlesFile = await downloadService.SaveSubtitles(videoFile, "translated", translation);
            convertedSubtitlesFile = Path.ChangeExtension(subtitlesFile, ".vtt");
            if (!await audioExtractService.ConvertSubtitles(subtitlesFile))
                throw new InvalidOperationException("The subtitles could not be converted.");

            string outputFile = downloadService.Finalize(videoFile);
            videoFile = null;
            convertedSubtitlesFile = null;

            return new ReelTranslation(Path.GetFileNameWithoutExtension(outputFile), language);
        }
        finally
        {
            DeleteTemporaryFile(audioFile);
            DeleteTemporaryFile(videoFile);
            DeleteTemporaryFile(subtitlesFile);
            DeleteTemporaryFile(convertedSubtitlesFile);
        }
    }

    private static void DeleteTemporaryFile(string? path)
    {
        if (path != null && File.Exists(path))
            File.Delete(path);
    }
}
