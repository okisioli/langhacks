using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using Okisioli.Teacups.Prompts;

namespace LanguageTools.Server.Services;

public sealed class ReelSubmissionService(
    OpenAiOptions options,
    AudioExtractService audioExtractService,
    ReelTranslateService translateService,
    ReelDownloadService downloadService,
    IPromptProvider prompts)
{
    private readonly SemaphoreSlim webSlots = new(2);

    public bool TryBeginWebRequest() => webSlots.Wait(0);

    public void EndWebRequest() => webSlots.Release();

    public async Task<ReelTranslation> TranslateAsync(string url, string language)
    {
        string? videoFile = null;
        string? audioFile = null;
        string? subtitlesFile = null;
        string? convertedSubtitlesFile = null;

        try
        {
            videoFile = await downloadService.DownloadVideo(url)
                ?? throw new InvalidOperationException("The video could not be downloaded.");
            audioFile = await audioExtractService.ExtractAudio(videoFile);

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
