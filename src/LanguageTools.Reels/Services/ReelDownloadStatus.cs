using System;
using System.Text.RegularExpressions;

namespace LanguageTools.Reels.Services;

public sealed class ReelDownloadStatus : EventArgs
{
    private static readonly Regex LinePattern = new(
        @"\[download\]\s+(?<percent>\d+(?:\.\d+)?)%",
        RegexOptions.Compiled);

    public double Percent { get; }

    private ReelDownloadStatus(double percent)
    {
        Percent = percent;
    }

    public static ReelDownloadStatus? Parse(string line)
    {
        var match = LinePattern.Match(line);
        if (!match.Success)
            return null;

        return new ReelDownloadStatus(double.Parse(
            match.Groups["percent"].Value,
            System.Globalization.CultureInfo.InvariantCulture));
    }
}
