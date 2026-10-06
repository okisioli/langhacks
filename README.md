# Development

Set these user-secrets to run the server:

- OpenAI:ApiKey
- Telegram:BotToken

# Staging

Set `STG_OPENAI_API_KEY` and `STG_TELEGRAM_BOT_TOKEN` in your environment, then run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build` from the repository root. The container listens on port 8080 and is available at `http://localhost:8081`.

To point a Telegram bot at the server, run this in PowerShell. Replace the token and public base URL; the webhook endpoint includes `/api/telegram/webhook`:

```powershell
$botToken = "YOUR_BOT_TOKEN"
$publicUrl = "https://myserver.apps.example.com"
curl.exe --data-urlencode "url=$publicUrl/api/telegram/webhook" `
    "https://api.telegram.org/bot$botToken/setWebhook"
```
