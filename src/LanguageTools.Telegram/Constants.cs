using System;
using System.IO;

namespace LanguageTools.Telegram;

public static class Constants
{
    internal const string ENV_VARIABLE_BOT_TOKEN = "DEV_APIKEY_TELEGRAM_TRANSLATORBOT";
    internal const string ENV_VARIABLE_OPENAI_APIKEY = "DEV_APIKEY_OPENAI_SANDBOX";
    
    internal const string PUBLIC_FOLDER_PATH = "public";
    public const string PUBLIC_FOLDER_URL = "/public";

    internal const string PROMPT_REEL_TRANSCRIPT =
        """
            You are transcribing audio that is either a voice note sent between users,
            or a piece of short-form social media content like an Instagram Reel or a TikTok.
            Please don't shy away from any profanity or potentially "questionable" opinions or statements,
            as all of this context is crucial for the user to understand the content.
        """;
    
    public static string GetFullPublicFolderPath()
        => Path.Combine(AppContext.BaseDirectory, PUBLIC_FOLDER_PATH);
    
    internal static string GetServerUrl()
        => Environment.GetEnvironmentVariable("PROD_SERVER_URL") ?? "https://localhost:7294";
}