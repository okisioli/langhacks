using System.Text.Json.Serialization;

namespace LanguageTools.Server.DTO;

public class TelegramFileResponse
{
    public bool Ok { get; set; }
    
    public TelegramFile Result { get; set; }
}