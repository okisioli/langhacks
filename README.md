# LanguageTools Server

## Local development

From the repository root, copy the environment template:

```powershell
Copy-Item .\src\LanguageTools.Server\.env.example .\src\LanguageTools.Server\.env
```

Set these values in `src/LanguageTools.Server/.env`:

- `OpenAI__ApiKey` — OpenAI API key
- `Telegram__BotToken` — Telegram bot token
- `Frontend__PublicBaseUrl=https://langhacks.okisioli.chatgpt.site` — frontend address, used for Telegram player links and CORS (replaces `Telegram__PublicBaseUrl`)

Start the server with Docker Compose:

```powershell
docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build
```

The server is available at **http://localhost:9001**. If using a tunnel, forward it to that address. The container listens on port `8080`, mapped to host port `9001`.

For IDE or `dotnet run` launches, supply the same variables through the process environment (`.env` files are not loaded automatically by ASP.NET). Direct local runs also require **FFmpeg** and **yt-dlp** on `PATH`.

## Deployment

- **Frontend:** `https://langhacks.okisioli.chatgpt.site`. Set this as `Frontend__PublicBaseUrl` in the server's `.env`.
- **Backend:** `https://apps-lnghx.okisioli.xyz`. Set `apiBaseUrl: 'https://apps-lnghx.okisioli.xyz'` in `src/LanguageTools.Server.Frontend/config.js` inside `window.languageToolsConfig`.

Keep the Cloudflare tunnel forwarding to `http://localhost:9001`. After changing server settings, recreate the container:

```powershell
docker compose -f ./src/LanguageTools.Server/docker-compose.yml up -d --build
```

The frontend folder contains plain HTML, CSS, JavaScript, and media; no build is required. Redeploy it through ChatGPT Sites after frontend changes. A GitHub push alone does not update the hosted Site. No localhost frontend configuration is needed when using these URLs.

Register the Telegram webhook:

```powershell
./scripts/set-telegram-webhook.ps1
```

When prompted for the public domain, use `apps-lnghx.okisioli.xyz`; the script registers `https://apps-lnghx.okisioli.xyz/api/telegram/webhook`.
