namespace котушки;

class Program
{
    internal static string ApiKey { get; private set; }
    
    static async Task Main(string[] args)
    {
        ApiKey = Environment.GetEnvironmentVariable("DEV_APIKEY_OPENAI_SANDBOX")
            ?? throw new InvalidOperationException("API key not present in environment variables.");
        
        const string file = "output.mp4";

        if (!File.Exists(file))
        {
            Console.WriteLine("Input file not found.");
            return;
        }

        Console.WriteLine("Sending audio to OpenAI...");
        var transcriber = new TranscribeService();
        string transcript = await transcriber.TranscribeFile(file);
        Console.WriteLine();

        Console.WriteLine("Transcription finished; rewriting in Latin...");
        var translator = new TranslateService();
        var latin = await translator.RewriteInLatin(transcript);
        
        Console.WriteLine(latin);
        File.WriteAllText("output.srt", latin);
    }
}