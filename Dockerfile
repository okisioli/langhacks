# Use official ASP.NET Core runtime image
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80

# Copy published app
COPY ./publish .

# Entry point
ENTRYPOINT ["dotnet", "LanguageTools.Telegram.dll"]