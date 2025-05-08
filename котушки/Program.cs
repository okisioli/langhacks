namespace котушки;

class Program
{
    static async Task Main(string[] args)
    {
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