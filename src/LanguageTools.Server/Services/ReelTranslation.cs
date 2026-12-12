using System;

namespace LanguageTools.Server.Services;

public sealed record ReelTranslation(string Id, string Language)
{
    public string VideoUrl => $"/public/{Id}.mp4";
    public string SubtitleUrl => $"/public/{Id}.translated.vtt";

    public string GetPlayerUrl(string serverBaseUrl) =>
        serverBaseUrl.TrimEnd('/') + "/view.html?v=" + Uri.EscapeDataString(Id)
        + "&label=" + Uri.EscapeDataString(Language);
}
