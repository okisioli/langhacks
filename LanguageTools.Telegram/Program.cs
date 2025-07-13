using LanguageTools.Core.Services;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Telegram;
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
builder.Services.AddSingleton<HttpClient>();

string openAiApiKey = Environment.GetEnvironmentVariable("DEV_APIKEY_OPENAI_SANDBOX")
    ?? throw new InvalidOperationException("API key not present in environment variables.");

// Custom services
builder.Services.AddSingleton<TelegramService>();
builder.Services.AddSingleton<StateManager>();
builder.Services.AddSingleton<MediaDownloadService>();
builder.Services.AddSingleton<MediaService>();
builder.Services.AddSingleton(new TranscribeService(openAiApiKey));
builder.Services.AddSingleton(new TranslateService(openAiApiKey));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

var telegramService = app.Services.GetRequiredService<TelegramService>();

app.MapPost("/api/telegram/webhook", OnUpdateReceived);

app.Run();

async Task<IResult> OnUpdateReceived([FromBody] Update update)
{
    Console.WriteLine($"Update type: {update.Type}");
    await telegramService.ProcessUpdate(update);
    return Results.Ok();
}

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}