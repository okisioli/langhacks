using System;
using System.IO;

namespace LanguageTools.Core;

public static class Constants
{
    public const string TempFolderPath = "temp";
    
    public static string GetFullTempFolderPath()
        => Path.Combine(AppContext.BaseDirectory, TempFolderPath);
    
    public static string GetLanguageIcon(string code) => $"https://hatscripts.github.io/circle-flags/flags/{code}.svg";
}