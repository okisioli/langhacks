# LanguageTools Server

The instructions below use these two URL placeholders. Substitute their current values wherever referenced:

- `FRONTEND_URL` = `https://langhacks.okisioli.chatgpt.site`
- `BACKEND_URL` = `https://apps-lnghx.okisioli.xyz`

## Local development

From the repository root, copy the environment template:

```powershell
Copy-Item .\src\LanguageTools.Server\.env.example .\src\LanguageTools.Server\.env
```

Set these values in `src/LanguageTools.Server/.env`:

- `OpenAI__ApiKey` — OpenAI API key
- `Telegram__BotToken` — Telegram bot token
- `Frontend__PublicBaseUrl` — set to `FRONTEND_URL` — welcome site address, used for CORS.
- `Server__PublicBaseUrl` — use `http://localhost:9001` for local playback or `BACKEND_URL` for public Telegram and web player links.

Start the server with Docker Compose:

```powershell
docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build
```

The server is available at **http://localhost:9001**. If using a tunnel, forward it to that address. The container listens on port `8080`, mapped to host port `9001`.

For IDE or `dotnet run` launches, supply the same variables through the process environment (`.env` files are not loaded automatically by ASP.NET). Direct local runs also require **FFmpeg** and **yt-dlp** on `PATH`.

The server's `appsettings.json` defines the OpenAI models. To override them for a deployment, set `OpenAI__ChatModel`, `OpenAI__TranscriptionModel`, or `OpenAI__TextToSpeechModel` in the environment. The transcription model must support plain-text and SRT output for the Telegram and reel workflows.

## Deployment

- Set `Frontend__PublicBaseUrl` in the server's `.env` to `FRONTEND_URL`.
- Set `Server__PublicBaseUrl` in the same file to `BACKEND_URL`.
- Set `window.languageToolsConfig.apiBaseUrl` in `src/LanguageTools.Welcome/config.js` to `BACKEND_URL`.

Keep the Cloudflare tunnel forwarding to `http://localhost:9001`. After changing server settings, recreate the container:

```powershell
docker compose -f ./src/LanguageTools.Server/docker-compose.yml up -d --build
```

`LanguageTools.Welcome` contains plain HTML, CSS, JavaScript, and media and requires no build. ASP.NET Core serves the video player at `/view/{id}` and hosts its assets. Redeploy it through ChatGPT Sites after frontend changes. A GitHub push alone does not update the hosted Site. No localhost frontend configuration is needed when using these URLs.

Register the Telegram webhook:

```powershell
./scripts/set-telegram-webhook.ps1
```

When prompted for the public domain, use the hostname from `BACKEND_URL`; the script registers `<BACKEND_URL>/api/telegram/webhook`.
