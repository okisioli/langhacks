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

        var service = new TranscribeService();

        Console.WriteLine("Sending audio to OpenAI...");
        string result = await service.TranscribeFile(file);

        Console.WriteLine();
        Console.WriteLine(result);
        
        File.WriteAllText("output.srt", result);
    }
}