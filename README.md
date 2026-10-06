# Local development

Runtime configuration comes from environment variables; user-secrets are not used. Set these Windows user environment variables:

- `DEV_OpenAI__ApiKey`
- `DEV_Telegram__BotToken`
- `DEV_Telegram__PublicBaseUrl` (use `http://localhost:8080` for local browser testing)

Run the `http` launch profile in `LanguageTools.Server`; it listens on `http://localhost:8080`. The CLI and desktop app use the same `DEV_OpenAI__ApiKey` variable.

# Staging

Set these Windows user environment variables for the Compose instance:

- `STG_OPENAI_API_KEY`
- `STG_TELEGRAM_BOT_TOKEN`
- `STG_TELEGRAM_PUBLIC_BASE_URL` (the public HTTPS URL)

From the repository root, run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build`. The container listens on port 8080 and is available at `http://localhost:8081`.
