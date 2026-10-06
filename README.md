# Local development

Runtime configuration comes from environment variables; user-secrets are not used. Set these Windows user environment variables:

- `DEV_OpenAI__ApiKey`
- `DEV_Telegram__BotToken`
- `DEV_LangHacks_Telegram__PublicBaseUrl` (use `http://localhost:8080` for local browser testing)
- `DEV_LangHacks_Application__PathBase` (optional; leave empty or unset when running at the site root)

Run the `http` launch profile in `LanguageTools.Server`; it listens on `http://localhost:8080`. The CLI and desktop app use the same `DEV_OpenAI__ApiKey` variable.

To test the dev copy through Cloudflare, give it its own path and public URL (for example, `/langhacks-dev`). Use a separate Telegram bot token for Development and Staging if both copies need to receive bot updates at the same time; Telegram has one active webhook URL per bot.

# Staging

Set these Windows user environment variables for the Compose instance:

- `STG_OPENAI_API_KEY`
- `STG_TELEGRAM_BOT_TOKEN`
- `STG_LANGHACKS_PUBLIC_URL_BASE` (the public HTTPS URL, including `/langhacks`)
- `STG_LANGHACKS_APP_PATH_BASE` (`/langhacks`)

From the repository root, run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build`. The container listens on port 8080 and is available locally at `http://localhost:8081`. Configure the Cloudflare route path as `^/langhacks(/.*)?$` and its service as `http://localhost:8081`; forward the prefix unchanged.
