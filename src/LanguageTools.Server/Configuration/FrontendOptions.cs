using System;

namespace LanguageTools.Server.Configuration;

public sealed class FrontendOptions
{
    public const string SectionName = "Frontend";

    public string PublicBaseUrl { get; init; } = string.Empty;

    // Optional extra browser origins, e.g. a local static development server.
    public string[] AdditionalOrigins { get; init; } = Array.Empty<string>();
}
