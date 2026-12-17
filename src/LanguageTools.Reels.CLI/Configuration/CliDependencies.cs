using System;
using System.IO;
using System.Linq;

namespace LanguageTools.Reels.CLI.Configuration;

internal static class CliDependencies
{
    private static readonly (string Name, string Command, string Url)[] dependencies =
    [
        ("FFmpeg", "ffmpeg", "https://github.com/FFmpeg/FFmpeg"),
        ("yt-dlp", "yt-dlp", "https://github.com/yt-dlp/yt-dlp")
    ];

    internal static bool CheckPath()
    {
        bool isWindows = OperatingSystem.IsWindows();
        string[] directories = (Environment.GetEnvironmentVariable("PATH") ?? string.Empty)
            .Split(Path.PathSeparator, StringSplitOptions.RemoveEmptyEntries);

        var missing = dependencies.Where(dependency =>
        {
            string executable = isWindows ? dependency.Command + ".exe" : dependency.Command;
            return !directories.Any(directory =>
                File.Exists(Path.Combine(isWindows ? directory.Trim('"') : directory, executable)));
        }).ToArray();

        if (missing.Length == 0)
            return true;

        Console.Error.WriteLine("Error: Install the following tools and make them available on PATH:");
        foreach (var dependency in missing)
            Console.Error.WriteLine($"- {dependency.Name} ({dependency.Url})");

        return false;
    }
}
