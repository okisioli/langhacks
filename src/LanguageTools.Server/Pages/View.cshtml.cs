using System;
using LanguageTools.Server.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace LanguageTools.Server.Pages;

public sealed class ViewModel : PageModel
{
    public ReelTranslation Reel { get; private set; } = null!;

    public void OnGet(Guid id, string? label)
    {
        Reel = new ReelTranslation(id.ToString("N"), string.IsNullOrWhiteSpace(label) ? "Translated" : label);
    }
}
