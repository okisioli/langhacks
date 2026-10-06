# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . ./
RUN dotnet restore src/LanguageTools.Server/LanguageTools.Server.csproj
RUN dotnet publish src/LanguageTools.Server/LanguageTools.Server.csproj \
    --configuration Release \
    --no-restore \
    --output /app/publish \
    /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

LABEL org.opencontainers.image.description="LanguageTools Server"

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

RUN mkdir -p /app/logs

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "LanguageTools.Server.dll"]
