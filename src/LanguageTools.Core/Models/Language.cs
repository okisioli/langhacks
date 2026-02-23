namespace LanguageTools.Core.Models;

public class Language
{
    public string Code { get; init; } = string.Empty;
    
    public string Name { get; init; } = string.Empty;

    public string Icon => Constants.GetLanguageIcon(Code);
}