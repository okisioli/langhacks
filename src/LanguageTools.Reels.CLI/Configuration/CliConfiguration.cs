using System;
using LanguageTools.Core.Configuration;
using Microsoft.Extensions.Configuration;

namespace LanguageTools.Reels.CLI.Configuration;

internal static class CliConfiguration
{
    internal static OpenAiOptions ReadOpenAiOptions(string[] args)
    {
        string environmentName = Environment.GetEnvironmentVariable("DOTNET_ENVIRONMENT")
            ?? Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT")
            ?? "Production";

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile($"appsettings.{environmentName}.json", optional: true)
            .AddUserSecrets<Program>(optional: true)
            .AddEnvironmentVariables()
            .AddCommandLine(args)
            .Build();

        return configuration.GetSection(OpenAiOptions.SectionName).Get<OpenAiOptions>()
            ?? new OpenAiOptions();
    }
}
