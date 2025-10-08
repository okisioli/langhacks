using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using LanguageTools.Telegram;
using LanguageTools.Telegram.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using Telegram.Bot.Types;
using CoreConstants = LanguageTools.Core.Constants;
using LogLevel = NLog.LogLevel;

var builder = WebApplication.CreateBuilder(args);

var logger = LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

builder.Logging.ClearProviders();
builder.Logging.AddNLog();

if (builder.Environment.IsDevelopment())
{
    builder.Services.AddRazorPages()
        .AddRazorRuntimeCompilation();
}
else
{
    builder.Services.AddRazorPages();
}

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddRazorPages();

string openAiApiKey = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_OPENAI_APIKEY)
    ?? throw new InvalidOperationException("OpenAI API key not present in environment variables.");

// Custom services

builder.Services.AddSingleton<AudioExtractService>();
builder.Services.AddSingleton<TranslateService>();
builder.Services.AddSingleton<ReelTranslateService>();;
builder.Services.AddSingleton(new ReelDownloadService(Constants.GetFullPublicFolderPath()));

builder.Services.AddSingleton<IChatService>(new ChatServiceOpenAI(openAiApiKey));
builder.Services.AddSingleton<ISpeechService>(new SpeechServiceOpenAI(openAiApiKey, Constants.PROMPT_REEL_TRANSCRIPT));

builder.Services.AddSingleton<TelegramChatService>();
builder.Services.AddSingleton<TelegramMediaDownloadService>();
builder.Services.AddSingleton<TelegramService>();

builder.Services.AddSingleton<HttpClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string fullPublicFolderPath = Path.Combine(AppContext.BaseDirectory, Constants.PUBLIC_FOLDER_PATH);
string fullTempFolderPath = Path.Combine(AppContext.BaseDirectory, CoreConstants.TEMP_FOLDER_PATH);

Directory.CreateDirectory(fullPublicFolderPath);
Directory.CreateDirectory(fullTempFolderPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(fullPublicFolderPath),
    RequestPath = Constants.PUBLIC_FOLDER_URL,
    ServeUnknownFileTypes = true,
    DefaultContentType = "application/octet-stream"
});
app.UseStaticFiles(); // Keep this existing line to serve from wwwroot as well
app.UseRouting();
app.UseAuthorization();
app.UseHttpsRedirection();

var telegramService = app.Services.GetRequiredService<TelegramService>();

app.MapPost("/api/telegram/webhook", OnUpdateReceived);
//app.MapGet("/api/telegram/view", () => Results.Content("<h1>Hello World</h1>", "text/html"));

app.MapRazorPages();

logger.Log(LogLevel.Info, "Server starting...");
app.Run();

async Task<IResult> OnUpdateReceived([FromBody] Update update)
{
    Console.WriteLine($"Update type: {update.Type}");
    await telegramService.PostUpdate(update);
    return Results.Ok();
}