using System;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using LanguageTools.Server.Configuration;
using LanguageTools.Server.Services;
using LanguageTools.Server.Services.Telegram;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using Telegram.Bot;
using Telegram.Bot.Types;
using Constants = LanguageTools.Server.Constants;
using CoreConstants = LanguageTools.Core.Constants;
using LogLevel = NLog.LogLevel;

var builder = WebApplication.CreateBuilder(args);

if (builder.Environment.IsDevelopment())
{
    builder.Configuration.AddEnvironmentVariables(prefix: "DEV_");
    builder.Configuration["Telegram:PublicBaseUrl"] = Environment.GetEnvironmentVariable("DEV_LangHacks_Telegram__PublicBaseUrl")
        ?? builder.Configuration["Telegram:PublicBaseUrl"];
    builder.Configuration["Application:PathBase"] = Environment.GetEnvironmentVariable("DEV_LangHacks_Application__PathBase")
        ?? builder.Configuration["Application:PathBase"];
}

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

OpenAiOptions openAiOptions = GetRequiredOptions<OpenAiOptions>(
    builder.Configuration,
    OpenAiOptions.SectionName,
    options => !string.IsNullOrWhiteSpace(options.ApiKey),
    $"Missing required configuration value '{OpenAiOptions.SectionName}:ApiKey'.");

TelegramOptions telegramOptions = GetRequiredOptions<TelegramOptions>(
    builder.Configuration,
    TelegramOptions.SectionName,
    options => !string.IsNullOrWhiteSpace(options.BotToken)
        && Uri.TryCreate(options.PublicBaseUrl, UriKind.Absolute, out Uri? publicBaseUri)
        && publicBaseUri is not null
        && (publicBaseUri.Scheme == Uri.UriSchemeHttp || publicBaseUri.Scheme == Uri.UriSchemeHttps),
    $"Set '{TelegramOptions.SectionName}:BotToken' and '{TelegramOptions.SectionName}:PublicBaseUrl' (an absolute HTTP(S) URL).");

string applicationPathBase = builder.Configuration["Application:PathBase"] ?? string.Empty;
if (applicationPathBase.Length > 0
    && (!applicationPathBase.StartsWith('/') || applicationPathBase.EndsWith('/')))
{
    throw new InvalidOperationException("Application:PathBase must be empty or start with '/' and have no trailing slash.");
}

if (!Uri.TryCreate(telegramOptions.PublicBaseUrl, UriKind.Absolute, out Uri? publicBaseUri)
    || publicBaseUri is null
    || publicBaseUri.AbsolutePath.TrimEnd('/') != applicationPathBase)
{
    throw new InvalidOperationException("Telegram:PublicBaseUrl path must match Application:PathBase.");
}

// Custom services

builder.Services.AddSingleton(openAiOptions);
builder.Services.AddSingleton(telegramOptions);
builder.Services.AddSingleton<AudioExtractService>();
builder.Services.AddSingleton<TranslateService>();
builder.Services.AddSingleton<ReelTranslateService>();;
builder.Services.AddSingleton(new ReelDownloadService(Constants.GetFullPublicFolderPath()));

builder.Services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(telegramOptions.BotToken));
builder.Services.AddSingleton<IChatService>(_ => new ChatServiceOpenAI(openAiOptions.ApiKey));
builder.Services.AddSingleton<ISpeechService>(_ => new SpeechServiceOpenAI(openAiOptions.ApiKey, Constants.PROMPT_REEL_TRANSCRIPT));

builder.Services.AddSingleton<ChatServiceFactory>();
builder.Services.AddSingleton<MediaDownloadService>();

builder.Services.AddSingleton<HttpClient>();

var app = builder.Build();
app.UsePathBase(applicationPathBase);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string fullPublicFolderPath = Path.Combine(AppContext.BaseDirectory, Constants.PUBLIC_FOLDER_PATH);
string fullTempFolderPath = Path.Combine(AppContext.BaseDirectory, CoreConstants.TempFolderPath);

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

var chatFactory = app.Services.GetRequiredService<ChatServiceFactory>();

app.MapPost("/api/telegram/webhook", OnUpdateReceived);
//app.MapGet("/api/telegram/view", () => Results.Content("<h1>Hello World</h1>", "text/html"));

app.MapRazorPages();

logger.Log(LogLevel.Info, "Server starting...");
app.Run();

async Task<IResult> OnUpdateReceived([FromBody] Update update)
{
    Console.WriteLine($"Update type: {update.Type}");

    if (update?.Message?.Chat.Id is { } chatId)
    {
        var chatService = chatFactory.GetChatService(chatId);
        await chatService.ProcessUpdate(update);
        // TODO add error handling
    }
    else
    {
        logger.Log(LogLevel.Warn, "Unexpected or invalid update received from Telegram; ignoring.");
        // TODO use different response code?
    }
    
    
    return Results.Ok();
}

static TOptions GetRequiredOptions<TOptions>(
    IConfiguration configuration,
    string sectionName,
    Func<TOptions, bool> isValid,
    string errorMessage)
    where TOptions : new()
{
    TOptions options = configuration.GetSection(sectionName).Get<TOptions>() ?? new TOptions();

    if (!isValid(options))
        throw new InvalidOperationException(errorMessage);

    return options;
}
