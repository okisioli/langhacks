# ===== Build stage =====
# FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
# WORKDIR /

# Copy the rest of the sources
# COPY ./src/ ./

# Restore dependencies
# RUN dotnet restore

# Publish the main project
# RUN dotnet publish ./LanguageTools.Telegram/LanguageTools.Telegram.csproj -c Release -o /out /p:UseAppHost=false

# ===== Runtime stage =====
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

# Listen on 8080 (non-root friendly)
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Copy published binaries
# COPY --from=build /out .
COPY ./out .

# Use the main web project's assembly name here
ENTRYPOINT ["dotnet", "LanguageTools.Telegram.dll"]
