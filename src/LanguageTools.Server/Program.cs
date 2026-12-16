using LanguageTools.Server.Configuration;
using LanguageTools.Server.Endpoints;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Extensions.Logging;
using NLog.Web;

var builder = WebApplication.CreateBuilder(args);

var logger = LogManager.Setup()
    .LoadConfigurationFromAppSettings()
    .GetCurrentClassLogger();
builder.Logging.ClearProviders();
builder.Logging.AddNLog();

builder.Services.AddLanguageToolsServer(builder.Configuration);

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

logger.Info("Server starting...");
app.Run();
