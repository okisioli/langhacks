using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using LanguageTools.Server.Services;
using Microsoft.AspNetCore.Http;
using LanguageTools.Server.Configuration;

namespace LanguageTools.Server.Endpoints;

public static class ReelEndpoints
{
    public sealed record TranslateRequest(string? Url, string? Language);

    public static async Task<IResult> TranslateAsync(
        TranslateRequest request, WebReelJobService jobs, ServerOptions server, CancellationToken cancellationToken)
    {
        IResult? rejection = Submit(request, jobs, out ReelJob? job);
        if (rejection is not null)
            return rejection;

        ReelJobSnapshot finished = await job!.Completion.WaitAsync(cancellationToken);
        return finished.Result is { } result
            ? Results.Ok(ToWebResult(result, server))
            : Error(finished.Error!, 422);
    }

    public static IResult Start(TranslateRequest request, WebReelJobService jobs)
    {
        IResult? rejection = Submit(request, jobs, out ReelJob? job);
        if (rejection is not null)
            return rejection;

        string statusUrl = $"/api/reels/jobs/{job!.Id}";
        return Results.Accepted(statusUrl, new { statusUrl });
    }

    public static IResult Status(Guid id, WebReelJobService jobs, ServerOptions server, HttpContext context)
    {
        context.Response.Headers.CacheControl = "no-store";
        ReelJobSnapshot? snapshot = jobs.Find(id);
        if (snapshot is null)
            return Error("This reel job is no longer available. Submit it again to retry.", 404);

        return Results.Ok(new
        {
            stage = snapshot.Stage.ToString(),
            message = snapshot.ProgressMessage,
            result = snapshot.Result is { } result ? ToWebResult(result, server) : null,
            error = snapshot.Error
        });
    }

    private static IResult? Submit(TranslateRequest request, WebReelJobService jobs, out ReelJob? job)
    {
        job = null;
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

        if (!jobs.TrySubmit(url, language, out job))
            return Error("We're processing other reels right now. Please try again shortly.", 429);

        return null;
    }

    private static WebResult ToWebResult(ReelTranslation translation, ServerOptions server) =>
        new(translation.GetPlayerUrl(server.PublicBaseUrl), translation.VideoUrl,
            translation.SubtitleUrl, translation.Language);

    private static IResult Error(string error, int statusCode) =>
        Results.Json(new { error }, statusCode: statusCode);

    private sealed record WebResult(string PlayerUrl, string VideoUrl, string SubtitleUrl, string Language);
}
