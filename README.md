# Development

Set these user-secrets before running the server:

- OpenAI:ApiKey
- Telegram:BotToken

Use the following commands from the `.\src\LanguageTools.Server\` folder

```powershell
dotnet user-secrets set "OpenAI:ApiKey" "your-key"
dotnet user-secrets set "Telegram:BotToken" "your-token"
```

# Staging

Set `STG_OPENAI_API_KEY` and `STG_TELEGRAM_BOT_TOKEN` in your environment, then run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build` from the repository root. The container listens on port 8080 and is available at `http://localhost:8081`.

To point a Telegram bot at the server, run [`scripts/set-telegram-webhook.ps1`](scripts/set-telegram-webhook.ps1) in PowerShell. It prompts for the public domain and bot token, then registers `https://<domain>/api/telegram/webhook` with Telegram.

```powershell
.\scripts\set-telegram-webhook.ps1
```
