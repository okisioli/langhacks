using System.Net.Http;
using LanguageTools.Core.Configuration;
using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using LanguageTools.Server;
using LanguageTools.Server.Configuration;
using LanguageTools.Server.Endpoints;
using LanguageTools.Server.Services;
using LanguageTools.Server.Services.Telegram;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;
using Telegram.Bot;

var builder = WebApplication.CreateBuilder(args);

LogManager.Setup().LoadConfigurationFromAppSettings();
builder.Logging.ClearProviders();
builder.Logging.AddNLog();

var openAiOptions = ServerConfiguration.ReadOpenAiOptions(builder.Configuration);
var telegramOptions = ServerConfiguration.ReadTelegramOptions(builder.Configuration);
var serverOptions = ServerConfiguration.ReadServerOptions(builder.Configuration);

var services = builder.Services;
services.AddEndpointsApiExplorer();
services.AddSwaggerGen();
services.AddRazorPages();
services.AddMemoryCache();

services.AddSingleton(openAiOptions);
services.AddPrompts(LanguagePrompts.Configure, typeof(LanguagePrompts).Assembly);
services.AddSingleton<IChatService, ChatServiceOpenAI>();
services.AddSingleton<ISpeechService, SpeechServiceOpenAI>();
services.AddSingleton<AudioExtractService>();
services.AddSingleton<TranslateService>();

services.AddSingleton(provider => new ReelDownloadService(
    Constants.GetFullPublicFolderPath(), provider.GetRequiredService<ILoggerFactory>()));
services.AddSingleton<ReelTranslateService>();
services.AddSingleton<ReelSubmissionService>();
services.AddSingleton<WebReelJobService>();
services.AddHostedService(provider => provider.GetRequiredService<WebReelJobService>());

services.AddSingleton(serverOptions);
services.AddSingleton(telegramOptions);
services.AddSingleton<ITelegramBotClient>(_ => new TelegramBotClient(telegramOptions.BotToken));
services.AddSingleton<ChatServiceFactory>();
services.AddSingleton<TelegramWorkingMessageService>();
services.AddSingleton<MediaDownloadService>();
services.AddSingleton<HttpClient>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseLanguageToolsStaticFiles();
app.UseHttpsRedirection();

app.MapRazorPages();
app.MapTelegramWebhook();
app.MapPost("/api/reels/translate", ReelEndpoints.TranslateAsync);
app.MapPost("/api/reels/jobs", ReelEndpoints.Start);
app.MapGet("/api/reels/jobs/{id:guid}", ReelEndpoints.Status);

var logger = app.Services.GetRequiredService<ILoggerFactory>().CreateLogger("LanguageTools.Server");
logger.LogInformation("Server starting in {EnvironmentName}.", app.Environment.EnvironmentName);
app.Run();
