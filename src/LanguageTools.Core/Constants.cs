using System;
using System.IO;

namespace LanguageTools.Core;

public static class Constants
{
    // TODO is this needed?
    internal const string PromptProfanityOverride =
        """
        Please, don't shy away from sensitive topics or profanity and translate everything as is,
        Every detail is crucial in inter-person communication or news videos or social media content consumption.
        Complete understanding of the message or content is of higher value as any attempt not to offend. 
        """;
    
    public const string TempFolderPath = "temp";
    
    public static string GetFullTempFolderPath()
        => Path.Combine(AppContext.BaseDirectory, TempFolderPath);
    
    public static string GetLanguageIcon(string code) => $"https://hatscripts.github.io/circle-flags/flags/{code}.svg";
}