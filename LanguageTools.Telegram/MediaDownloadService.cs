using LanguageTools.Telegram.DTO;
using Telegram.Bot.Types;

namespace LanguageTools.Telegram;

public class MediaDownloadService
{
    private readonly HttpClient httpClient;
    private readonly string botToken;

    public MediaDownloadService(HttpClient httpClient)
    {
        this.httpClient = httpClient;
        botToken = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_BOT_TOKEN) 
            ?? throw new Exception("Bot token environment variable not set");
    }
    
    public async Task<string> DownloadAudio(Voice voiceMessage)
    {
        string filePath = await GetTelegramFilePath(voiceMessage.FileId);
        return await DownloadFile(filePath);
    }

    public async Task<string> DownloadVideo(VideoNote videoNote)
    {
        string filePath = await GetTelegramFilePath(videoNote.FileId);
        return await DownloadFile(filePath);
    }

    private async Task<string> DownloadFile(string telegramPath)
    {
        if (string.IsNullOrEmpty(telegramPath))
            throw new ArgumentNullException(nameof(telegramPath));
        
        string fileUrl = $"https://api.telegram.org/file/bot{botToken}/{telegramPath}";
        Console.WriteLine($"Media URL: {fileUrl}");

        string ext = Path.GetExtension(telegramPath);
        string tempFileName = $"{DateTime.Now.Ticks}{ext}";
        
        var httpStream = await httpClient.GetStreamAsync(fileUrl);
        await using var fileStream = File.Create(tempFileName);
        await httpStream.CopyToAsync(fileStream);

        return tempFileName;
    }

    private async Task<string> GetTelegramFilePath(string fileId)
    {        
        var response = await httpClient.GetAsync("https://api.telegram.org/bot{botToken}/getFile?file_id={fileId}");
        string msg = response.Content.ToString();
        
        var fileInfoResp = await httpClient.GetFromJsonAsync<TelegramFileResponse>(
            $"https://api.telegram.org/bot{botToken}/getFile?file_id={fileId}");

        return fileInfoResp?.Result?.FilePath;
    }
}