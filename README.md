# LanguageTools Server

ASP.NET Core serves the Welcome page at `/`, the reel translation API, the Telegram webhook, and the Razor video player at `/view/{id}`. The Welcome page and its assets live in `src/LanguageTools.Server/wwwroot`.

## Local development

From the repository root, copy the environment template:

```powershell
Copy-Item .\src\LanguageTools.Server\.env.example .\src\LanguageTools.Server\.env
```

Set `OpenAI__ApiKey` and `Telegram__BotToken` in the server's `.env`. Leave `Server__PublicBaseUrl` as `http://localhost:9001` for local playback.

Start the server with Docker Compose and open [Welcome](http://localhost:9001):

```powershell
docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build
```

The container listens on port `8080`, mapped to host port `9001`. For IDE or `dotnet run` launches, supply the same settings through the process environment and match `Server__PublicBaseUrl` to the server's listening URL. Direct local runs require **FFmpeg** and **yt-dlp** on `PATH`.

## Logging

- **Location** - `logs/` relative to the server binaries (`/app/logs/` in Docker)
- **Log files** - All three use one JSON object per line, with named event fields
  - `app.log` - Application events at `Info` and above, plus errors and fatal events from any logger
  - `app.debug.log` - Application and `System.*` events at `Trace` and above
  - `server.log` - ASP.NET Core events at `Info` and above
- **Console** - Text output with level-based highlighting in interactive terminals

## Deployment

Keep the Cloudflare tunnel forwarding to `http://localhost:9001` and set `Server__PublicBaseUrl` in the server's `.env` to the public tunnel URL. Use that URL to open the Welcome page and share Telegram playback links. Recreate the container after changing the settings or site assets:

```powershell
docker compose -f ./src/LanguageTools.Server/docker-compose.yml up -d --build
```

Register the Telegram webhook:

```powershell
./scripts/set-telegram-webhook.ps1
```

When prompted, enter the public tunnel hostname. The script registers the `/api/telegram/webhook` path.
