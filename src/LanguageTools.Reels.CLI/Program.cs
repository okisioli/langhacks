using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;

namespace LanguageTools.Reels;

class Program
{
    private static string OutputPath = "C:\\Users\\olive\\Reels"; 
    private static string PrimarySubtitlesSuffix = "00";
    
    internal static string ApiKey { get; private set; }
    
    static async Task Main(string[] args)
    {
        ApiKey = Environment.GetEnvironmentVariable("DEV_APIKEY_OPENAI_SANDBOX")
            ?? throw new InvalidOperationException("API key not present in environment variables.");

        Console.WriteLine("Enter the reel's URL:");
        string url = Console.ReadLine();

        var mediaService = new AudioExtractService();
        var localMediaService = new ReelDownloadService(OutputPath);

        string videoFile = await localMediaService.DownloadVideo(url);
        string audioFile = await mediaService.ExtractAudio(videoFile);

        Console.WriteLine();
        Console.WriteLine("Sending audio to OpenAI...");
        
        var transcriber = new SpeechServiceOpenAI(ApiKey, DefaultPrompt);
        transcriber.Timestamps = true;
        string transcript = await transcriber.TranscribeFile(audioFile);

        var chatService = new ChatServiceOpenAI(ApiKey);
        var translateService = new TranslateService(chatService);
        var reelTranslator = new ReelTranslateService(translateService);

        await Task.WhenAll
        (
            Task.Run(async () =>
            {
                Console.WriteLine("Starting language detection...");
                string detectedLanguage = await translateService.DetectLanguage(transcript);
                Console.WriteLine($"Detected language is: {detectedLanguage}");
                await localMediaService.SaveSubtitles(videoFile, detectedLanguage, transcript);
                Console.WriteLine("Original subtitles saved.");
                
                var rewriteService = new LatinRewriteService();
                if (rewriteService.CanRewrite(detectedLanguage))
                {
                    string rewritten = await rewriteService.RewriteInLatin(transcript, detectedLanguage);
                    await localMediaService.SaveSubtitles(videoFile, PrimarySubtitlesSuffix, rewritten);
                    Console.WriteLine("Original subtitles in Latin saved.");
                }
            }),
            Task.Run(async () =>
            {
                Console.WriteLine("Starting English translation...");
                string english = await reelTranslator.TranslateReel(transcript, "English");
                await localMediaService.SaveSubtitles(videoFile, "en", english);
                Console.WriteLine("English subtitles saved.");
            }),
            Task.Run(async () =>
            {
                Console.WriteLine("Starting Czech translation...");
                string english = await reelTranslator.TranslateReel(transcript, "Czech");
                await localMediaService.SaveSubtitles(videoFile, "cz", english);
                Console.WriteLine("Czech subtitles saved.");
            })
        );
        
        localMediaService.Finalize(videoFile);
        Console.WriteLine("Video saved.");
    }
    
    private const string DefaultPrompt =
        """
        You are transcribing audio from an Instagram reel or similar short-form content.
        The language is most likely either Ukrainian or Russian.
        Please don't shy away from any profanity or potentially "questionable" opinions or statements,
        as all of this context is crucial for the user to understand the content.
        """;
}