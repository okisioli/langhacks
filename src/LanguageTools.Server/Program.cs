using System;
using System.IO;
using System.Linq;
using LanguageTools.Server.Endpoints;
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
using Microsoft.AspNetCore.StaticFiles;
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

var logger = LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();

builder.Logging.ClearProviders();
builder.Logging.AddNLog();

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
    options => !string.IsNullOrWhiteSpace(options.BotToken),
    $"Missing required configuration value '{TelegramOptions.SectionName}:BotToken'.");

FrontendOptions frontendOptions = GetRequiredOptions<FrontendOptions>(
    builder.Configuration, FrontendOptions.SectionName,
    options => Uri.TryCreate(options.PublicBaseUrl, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment)
        && string.IsNullOrEmpty(uri.UserInfo),
    "Frontend:PublicBaseUrl must be an absolute HTTP or HTTPS frontend base URL without query or fragment.");

ServerOptions serverOptions = GetRequiredOptions<ServerOptions>(
    builder.Configuration, ServerOptions.SectionName,
    options => Uri.TryCreate(options.PublicBaseUrl, UriKind.Absolute, out Uri? uri)
        && (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
        && string.IsNullOrEmpty(uri.Query) && string.IsNullOrEmpty(uri.Fragment)
        && string.IsNullOrEmpty(uri.UserInfo),
    "Server:PublicBaseUrl must be an absolute HTTP or HTTPS server base URL without query or fragment.");

string frontendOrigin = new Uri(frontendOptions.PublicBaseUrl).GetLeftPart(UriPartial.Authority);
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy
    .WithOrigins(new[] { frontendOrigin }.Concat(frontendOptions.AdditionalOrigins).ToArray())
    .WithMethods("GET", "HEAD", "POST")
    .WithHeaders("Content-Type", "Accept")));

// Custom services

builder.Services.AddSingleton(openAiOptions);
builder.Services.AddSingleton(telegramOptions);
builder.Services.AddSingleton(serverOptions);
builder.Services.AddSingleton<AudioExtractService>();
builder.Services.AddSingleton<TranslateService>();
builder.Services.AddSingleton<ReelTranslateService>();;
builder.Services.AddSingleton(new ReelDownloadService(Constants.GetFullPublicFolderPath()));
builder.Services.AddSingleton<ReelSubmissionService>();

builder.Services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(telegramOptions.BotToken));
builder.Services.AddSingleton<IChatService>(_ => new ChatServiceOpenAI(openAiOptions.ApiKey, openAiOptions.ChatModel));
builder.Services.AddSingleton<ISpeechService>(_ => new SpeechServiceOpenAI(
    openAiOptions.ApiKey,
    openAiOptions.TranscriptionModel,
    openAiOptions.TextToSpeechModel,
    Constants.PROMPT_REEL_TRANSCRIPT));

builder.Services.AddSingleton<ChatServiceFactory>();
builder.Services.AddSingleton<TelegramWorkingMessageService>();
builder.Services.AddSingleton<MediaDownloadService>();

builder.Services.AddSingleton<HttpClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string fullPublicFolderPath = Path.Combine(AppContext.BaseDirectory, Constants.PUBLIC_FOLDER_PATH);
string fullTempFolderPath = Path.Combine(AppContext.BaseDirectory, CoreConstants.TempFolderPath);

Directory.CreateDirectory(fullPublicFolderPath);
Directory.CreateDirectory(fullTempFolderPath);

// CORS must run before static media so cross-origin video and subtitle requests receive headers.
app.UseRouting();
app.UseCors();

var mediaContentTypes = new FileExtensionContentTypeProvider();
mediaContentTypes.Mappings[".vtt"] = "text/vtt";

app.UseStaticFiles();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(fullPublicFolderPath),
    RequestPath = Constants.PUBLIC_FOLDER_URL,
    ContentTypeProvider = mediaContentTypes
});
app.UseHttpsRedirection();

var chatFactory = app.Services.GetRequiredService<ChatServiceFactory>();

app.MapRazorPages();
app.MapPost("/api/telegram/webhook", OnUpdateReceived);
app.MapPost("/api/reels/translate", ReelEndpoints.TranslateAsync);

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
