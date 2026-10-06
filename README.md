# Development

Set these user-secrets to run the server:

- OpenAI:ApiKey
- Telegram:BotToken

# Staging

Set `STG_OPENAI_API_KEY` and `STG_TELEGRAM_BOT_TOKEN` in your environment, then run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build` from the repository root. The container listens on port 8080 and is available at `http://localhost:8081`.
