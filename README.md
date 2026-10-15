# Development

Set these user-secrets before running the server:

- OpenAI:ApiKey
- Telegram:BotToken

Use the following commands from the `.\src\LanguageTools.Server\` folder

```powershell
dotnet user-secrets set "OpenAI:ApiKey" "your-key"
dotnet user-secrets set "Telegram:BotToken" "your-token"
```

The landing-page conversation mock is defined in `src/LanguageTools.Server/wwwroot/conversation-effect.js`. Message IDs start at zero; voice messages include their recording duration in seconds, and other messages omit it. Each message has a `file` string: voice messages specify their asset URL, and other messages use an empty string. An empty voice file falls back to `/voice1.mp4`, `/voice2.mp4`, etc., in voice-message order. Waveforms remain illustrative; playback progress uses the actual file length.

In `src/LanguageTools.Server/wwwroot/variables.css`, `--conversation-word-transition-chance` sets the percentage chance that each new message toggles a location word between Latin and Cyrillic (default: 20). `--conversation-word-kyiv-share` sets Kyiv's share of those triggers (default: 50); the rest toggle Ukraine. Both values range from 0 to 100. These toggles use the same fade as hovering and retain their new text until another toggle or hover changes it.

The three sample voice assets are checked into `src/LanguageTools.Server/wwwroot` as mono AAC audio in MP4 containers. They were synthesized with OpenAI `gpt-4o-mini-tts` and contain AI-generated voices:

| Asset | Voice | Spoken text | Duration |
| --- | --- | --- | --- |
| `voice1.mp4` | Female Ukrainian (`marin`) | Скільки коштує піца пепероні? | 2.6 s |
| `voice2.mp4` | Female Ukrainian (`marin`) | All five Ukrainian alternatives from message 7, in order, without spoken list numbers | 15 s |
| `voice3.mp4` | Male English (`cedar`) | When does the metro close? | 2.15 s |

# Staging

Set `STG_OPENAI_API_KEY` and `STG_TELEGRAM_BOT_TOKEN` in your environment, then run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build` from the repository root. The container listens on port 8080 and is available at `http://localhost:8081`.

To point a Telegram bot at the server, run [`scripts/set-telegram-webhook.ps1`](scripts/set-telegram-webhook.ps1) in PowerShell. It prompts for the public domain and bot token, then registers `https://<domain>/api/telegram/webhook` with Telegram.

```powershell
.\scripts\set-telegram-webhook.ps1
```
