namespace котушки;

public class LatinRewriteService
{
    public bool CanRewrite(string detectedLanguage)
    {
        return (detectedLanguage) switch
        {
            "uk" => true,
            "ru" => true,
            _ => false
        };
    }
    
    public async Task<string> RewriteInLatin(string text, string detectedLanguage)
    {
        return text;
    }
}