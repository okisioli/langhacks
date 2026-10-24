using System;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Server.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace LanguageTools.Server.Pages;

public class Index(ReelSubmissionService reels, ILogger<Index> logger) : PageModel
{
    public void OnGet()
    {
    }

    public async Task<IActionResult> OnPostTranslateAsync(string? url, string? language)
    {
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
            string playerUrl = await reels.TranslateAsync(url, language);
            return new JsonResult(new { playerUrl });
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

    private static JsonResult Error(string error, int statusCode) =>
        new(new { error }) { StatusCode = statusCode };
}
