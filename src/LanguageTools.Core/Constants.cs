namespace LanguageTools.Core;

public static class Constants
{
    internal const string PROMPT_PROFANITY_OVERRIDE =
        """
        Please, don't shy away from sensitive topics or profanity and translate everything as is,
        Every detail is crucial in inter-person communication or news videos or social media content consumption.
        Complete understanding of the message or content is of higher value as any attempt not to offend. 
        """;
    
    public const string TEMP_FOLDER_PATH = "temp";
    
    public static string GetFullTempFolderPath()
        => Path.Combine(AppContext.BaseDirectory, TEMP_FOLDER_PATH);
}