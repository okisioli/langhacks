namespace котушки;

class Program
{
    private static string OutputPath = "C:\\Users\\olive\\Reels"; 
    
    internal static string ApiKey { get; private set; }
    
    static async Task Main(string[] args)
    {
        ApiKey = Environment.GetEnvironmentVariable("DEV_APIKEY_OPENAI_SANDBOX")
            ?? throw new InvalidOperationException("API key not present in environment variables.");

        Console.WriteLine("Enter the reel's URL:");
        string url = Console.ReadLine();

        var mediaService = new LocalMediaService(OutputPath);

        string videoFile = await mediaService.DownloadVideo(url);
        string audioFile = await mediaService.ExtractAudio(videoFile);

        Console.WriteLine();
        Console.WriteLine("Sending audio to OpenAI...");
        var transcriber = new TranscribeService();
        string transcript = await transcriber.TranscribeFile(audioFile);

        Console.WriteLine("Transcription finished; rewriting in Latin...");
        var translator = new TranslateService();
        var latin = await translator.RewriteInLatin(transcript);

        await mediaService.SaveSubtitles(videoFile, "ua", latin);
        mediaService.Finalize(videoFile);
    }
}