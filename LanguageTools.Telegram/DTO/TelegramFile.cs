using System.Text.Json.Serialization;

namespace LanguageTools.Telegram.DTO;

public class TelegramFile
{
    [JsonPropertyName("file_id")]
    public string FileId { get; set; }
    
    [JsonPropertyName("file_path")]
    public string FilePath { get; set; }
}