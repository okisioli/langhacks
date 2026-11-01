using System;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Server.Services;
using Microsoft.AspNetCore.Http;
using LanguageTools.Server.Configuration;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Server.Endpoints;

public static class ReelEndpoints
{
    public sealed record TranslateRequest(string? Url, string? Language);

    public static async Task<IResult> TranslateAsync(
        TranslateRequest request, ReelSubmissionService reels, FrontendOptions frontend,
        ILogger<ReelSubmissionService> logger)
    {
        string? url = request.Url;
        string? language = request.Language;
        if (url == null || url.Length > 4096
            || !Uri.TryCreate(url, UriKind.Absolute, out Uri? uri)
            || (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps)
            || uri.IsLoopback || !string.IsNullOrEmpty(uri.UserInfo))
            return Error("Enter a public HTTP or HTTPS reel URL.", 400);

        language = string.IsNullOrWhiteSpace(language) ? "English" : language.Trim();
        if (language.Length > 80 || !language.All(
                character => char.IsLetter(character) || character is ' ' or '-' or '(' or ')'))
            return Error("Enter a language name, such as English or Ukrainian.", 400);

        if (!reels.TryBeginWebRequest())
            return Error("We're processing other reels right now. Please try again shortly.", 429);

        try
        {
            ReelTranslation translation = await reels.TranslateAsync(url, language);
            return Results.Ok(new { playerUrl = translation.GetPlayerUrl(frontend.PublicBaseUrl),
                translation.VideoUrl, translation.SubtitleUrl, translation.Language });
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Web reel translation failed.");
            return Error("We couldn't process this reel. Check that the link is public and downloadable, then try again.", 422);
        }
        finally
        {
            reels.EndWebRequest();
        }
    }

    private static IResult Error(string error, int statusCode) =>
        Results.Json(new { error }, statusCode: statusCode);
}
