# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

COPY src/ ./
RUN dotnet restore LanguageTools.Telegram/LanguageTools.Telegram.csproj
RUN dotnet publish LanguageTools.Telegram/LanguageTools.Telegram.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app

LABEL org.opencontainers.image.source="https://github.com/oli-g-sk/langhacks"
LABEL org.opencontainers.image.description="LangHacks Telegram server"

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

RUN mkdir -p /app/logs

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LanguageTools.Telegram.dll"]
