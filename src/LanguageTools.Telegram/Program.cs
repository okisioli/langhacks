using LanguageTools.Core.Services;
using LanguageTools.Core.Services.Interfaces;
using LanguageTools.Core.Services.OpenAI;
using LanguageTools.Reels.Services;
using LanguageTools.Telegram;
using LanguageTools.Telegram.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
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
builder.Services.AddRazorPages();

string openAiApiKey = Environment.GetEnvironmentVariable(Constants.ENV_VARIABLE_OPENAI_APIKEY)
    ?? throw new InvalidOperationException("OpenAI API key not present in environment variables.");

// Custom services
builder.Services.AddSingleton<TelegramMessageService>();
builder.Services.AddSingleton<TelegramMediaDownloadService>();
builder.Services.AddSingleton<AudioExtractService>();
builder.Services.AddSingleton<TranslateService>();
builder.Services.AddSingleton<ReelTranslateService>();;
builder.Services.AddSingleton(new ReelDownloadService(workingDirectory));

builder.Services.AddSingleton<IChatService>(new ChatServiceOpenAI(openAiApiKey));
builder.Services.AddSingleton<ISpeechService>(new SpeechServiceOpenAI(openAiApiKey));

builder.Services.AddSingleton<HttpClient>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

string fullPublicFolderPath = Path.Combine(AppContext.BaseDirectory, Constants.PUBLIC_FOLDER_PATH);
string fullTempFolderPath = Path.Combine(AppContext.BaseDirectory, Constants.TEMP_FOLDER_PATH);

Directory.CreateDirectory(fullPublicFolderPath);
Directory.CreateDirectory(fullTempFolderPath);

app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(fullPublicFolderPath),
    RequestPath = Constants.PUBLIC_FOLDER_URL,
});
app.UseStaticFiles(); // Keep this existing line to serve from wwwroot as well
app.UseRouting();
app.UseAuthorization();
app.UseHttpsRedirection();

var telegramService = app.Services.GetRequiredService<TelegramMessageService>();

app.MapPost("/api/telegram/webhook", OnUpdateReceived);
//app.MapGet("/api/telegram/view", () => Results.Content("<h1>Hello World</h1>", "text/html"));

app.MapRazorPages();

app.Run();

async Task<IResult> OnUpdateReceived([FromBody] Update update)
{
    Console.WriteLine($"Update type: {update.Type}");
    await telegramService.ProcessUpdate(update);
    return Results.Ok();
}