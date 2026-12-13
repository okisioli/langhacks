using System;
using System.IO;

namespace LanguageTools.Server;

public static class Constants
{
    internal const string PUBLIC_FOLDER_PATH = "public";
    public const string PUBLIC_FOLDER_URL = "/public";

    public static string GetFullPublicFolderPath()
        => Path.Combine(AppContext.BaseDirectory, PUBLIC_FOLDER_PATH);
}
