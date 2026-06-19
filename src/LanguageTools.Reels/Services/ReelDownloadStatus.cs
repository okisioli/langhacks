using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace LanguageTools.Reels.Services;

public sealed class ReelDownloadStatus : EventArgs
{
    private static readonly Regex LinePattern = new(
        @"\[download\]\s+(?<percent>[\d\.]+)% of\s+(?<size>[\d\.]+)(?<sizeUnit>\w+)\s+at\s+(?<speed>[\d\.]+)(?<speedUnit>\w+/s)\s+ETA\s+(?<eta>\d{2}:\d{2})",
        RegexOptions.Compiled);

    public double Percent { get; }
    public double SizeInBytes { get; }
    public double SpeedInBytesPerSecond { get; }
    public TimeSpan Eta { get; }

    private ReelDownloadStatus(double percent, double sizeInBytes, double speedInBytesPerSecond, TimeSpan eta)
    {
        Percent = percent;
        SizeInBytes = sizeInBytes;
        SpeedInBytesPerSecond = speedInBytesPerSecond;
        Eta = eta;
    }

    public static ReelDownloadStatus? Parse(string line)
    {
        var match = LinePattern.Match(line);
        if (!match.Success)
            return null;

        double percent = double.Parse(match.Groups["percent"].Value, CultureInfo.InvariantCulture);
        double size = double.Parse(match.Groups["size"].Value, CultureInfo.InvariantCulture);
        double speed = double.Parse(match.Groups["speed"].Value, CultureInfo.InvariantCulture);
        string sizeUnit = match.Groups["sizeUnit"].Value;
        string speedUnit = match.Groups["speedUnit"].Value;
        TimeSpan eta = TimeSpan.ParseExact(match.Groups["eta"].Value, "mm\\:ss", CultureInfo.InvariantCulture);

        return new ReelDownloadStatus(
            percent,
            ConvertToBytes(size, sizeUnit),
            ConvertToBytes(speed, speedUnit.Replace("/s", "")),
            eta);
    }

    private static double ConvertToBytes(double value, string unit)
    {
        switch (unit)
        {
            case "B": return value;
            case "KiB": return value * 1024;
            case "MiB": return value * 1024 * 1024;
            case "GiB": return value * 1024 * 1024 * 1024;
            default: throw new ArgumentException("Unknown unit: " + unit);
        }
    }
}
