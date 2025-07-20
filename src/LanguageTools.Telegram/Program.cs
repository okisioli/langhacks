using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using LanguageTools.Telegram;
using LanguageTools.Telegram.Services;
using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;

string workingDirectory = Path.Combine(AppContext.BaseDirectory, "temp");
if (!Directory.Exists(workingDirectory))
    Directory.CreateDirectory(workingDirectory);
Directory.SetCurrentDirectory(AppContext.BaseDirectory);

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

string openAiApiKey = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_OPENAI_APIKEY)
    ?? throw new InvalidOperationException("OpenAI API key not present in environment variables.");

// Custom services
builder.Services.AddSingleton<TelegramMessageService>();
builder.Services.AddSingleton<TelegramMediaDownloadService>();
builder.Services.AddSingleton<IWebMediaDownloadService, WebMediaDownloadService>();

builder.Services.AddSingleton<IChatService>(new ChatServiceOpenAI(openAiApiKey));
builder.Services.AddSingleton(new TranscribeService(openAiApiKey));
builder.Services.AddSingleton(new TranslateService(openAiApiKey));
builder.Services.AddSingleton(new ReelTranslateService(openAiApiKey));

builder.Services.AddSingleton(new ReelDownloadService(workingDirectory));
builder.Services.AddSingleton<HttpClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var telegramService = app.Services.GetRequiredService<TelegramMessageService>();

app.MapPost("/api/telegram/webhook", OnUpdateReceived);

app.Run();

async Task<IResult> OnUpdateReceived([FromBody] Update update)
{
    Console.WriteLine($"Update type: {update.Type}");
    await telegramService.ProcessUpdate(update);
    return Results.Ok();
}