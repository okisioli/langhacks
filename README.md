# Development

For local hosting through Docker Compose, copy the server's environment template from the repository root:

```powershell
Copy-Item .\src\LanguageTools.Server\.env.example .\src\LanguageTools.Server\.env
```

Fill in `OpenAI__ApiKey`, `Telegram__BotToken`, and `Telegram__PublicBaseUrl` in that `.env` file. Set the public URL to your externally reachable HTTPS address, such as your Cloudflare tunnel domain. The file is ignored by Git and excluded from Docker builds; Compose injects its values at runtime.

Then run `docker compose -f .\src\LanguageTools.Server\docker-compose.yml up --build`. The server is available locally at `http://localhost:9001`; point the tunnel at that address.

For direct IDE or `dotnet run` launches, supply the same three environment variables through the launch environment. ASP.NET reads environment variables automatically, but does not load `.env` files itself. Direct local runs also require FFmpeg and yt-dlp on PATH.

The landing-page conversation mock is defined in `src/LanguageTools.Server/wwwroot/conversation-effect.js`. Message IDs start at zero; voice messages include their recording duration in seconds, and other messages omit it. Each message has a `file` string: voice messages specify their asset URL, and other messages use an empty string. An empty voice file falls back to `/voice1.mp4`, `/voice2.mp4`, etc., in voice-message order. Waveforms remain illustrative; playback progress uses the actual file length.

Below 64rem, the hero overlays the conversation on a 150vh page. In `src/LanguageTools.Server/wwwroot/variables.css`, `--mobile-page-height` sets the page height, `--mobile-hero-top-margin` sets the hero's top margin (default: 3rem), and `--mobile-hero-gradient-tail` controls how far its soft background gradient extends below the hero (default: 18rem).

Mobile starts with the first four messages already visible, then messages arrive one at a time after a two-second pause. The stack slides at `--mobile-conversation-speed` pixels per second (default: 300), with a 12px gap between messages; longer messages take longer to slide into place at the same speed. The incoming fade lasts at most as long as its slide. Messages enter from the page's bottom fade and are removed only once fully above the top; removal preserves the position of the remaining messages. Offscreen voice messages can finish playing, with retained history and timestamps bounded to 50 messages. Reduced motion shows a static conversation. Desktop keeps its timed message transitions.

In `src/LanguageTools.Server/wwwroot/variables.css`, `--conversation-word-transition-chance` sets the percentage chance that each new message toggles a location word between Latin and Cyrillic (default: 20). `--conversation-word-kyiv-share` sets Kyiv's share of those triggers (default: 50); the rest toggle Ukraine. Both values range from 0 to 100. These toggles use the same fade as hovering and retain their new text until another toggle or hover changes it.

The three sample voice assets are checked into `src/LanguageTools.Server/wwwroot` as mono AAC audio in MP4 containers. They were synthesized with OpenAI `gpt-4o-mini-tts` and contain AI-generated voices:

| Asset | Voice | Spoken text | Duration |
| --- | --- | --- | --- |
| `voice1.mp4` | Female Ukrainian (`marin`) | Скільки коштує піца пепероні? | 2.6 s |
| `voice2.mp4` | Female Ukrainian (`marin`) | All five Ukrainian alternatives from message 7, in order, without spoken list numbers | 15 s |
| `voice3.mp4` | Male English (`cedar`) | When does the metro close? | 2.15 s |

# Reel translation

The landing page's **Translate a reel** button opens a dialog. Paste a public reel URL, choose a subtitle language (English by default), and click **Translate**. The searchable picker includes ISO 639-1 language names, local SVG flags for common choices, and accepts other language names. These are suggestions rather than a guaranteed model-support list; translation quality varies by language.

The web form and Telegram URL handler share `ReelSubmissionService`: yt-dlp downloads a single video in MP4 format, Whisper transcribes it with timestamps, the existing translation service translates its subtitles, and FFmpeg converts them to WebVTT. The existing `/api/telegram/view` player appears inside the dialog. Download/processing failures show a retryable error; dedicated reel-only validation remains separate. The web endpoint uses Razor antiforgery protection and accepts up to two simultaneous translations. Processing continues if the dialog is closed; keep the page open to receive its result. No new packages or external flag requests are required.

# Telegram commands

`/reel https://example.com/video` downloads a public video and returns a player link with translated subtitles. Pasting a URL by itself only prompts you to use `/reel`; it does not download or translate the video. Missing or invalid `/reel` URLs receive usage instructions. Reel URLs must use HTTP or HTTPS.

`/to Ukrainian` sets the target language (language names may contain spaces). Text, voice messages, and video notes become the original input for subsequent commands. `/alt` generates alternatives from that input's translation, and repeating `/alt` generates new variants from the same translation. `/speak` reads the latest translation or all of the latest alternatives. Changing `/to` keeps the original input but clears the previous translation and alternatives: the next `/speak` or `/alt` silently translates the original input into the new language first. Before any input has been translated, these commands ask for a text or voice message. Conversation state is held in memory and resets when the server restarts. While a request is being processed, additional requests receive a “Please wait” response and must be retried after it finishes.

# Telegram working message

Each accepted Telegram request gets a quiet reply showing `Please wait [▯▯▯▯▯]`. The same message is edited to fill the five blocks and empty them again while processing continues. This is an activity animation, not a completion percentage. The message is deleted after the response is sent or processing fails. Additional requests while busy still receive the existing “Please wait” response and must be retried once the original operation finishes.

The effect is isolated in `src/LanguageTools.Server/Services/Telegram/TelegramWorkingMessageService.cs`. Edit its label, block characters, bar width, frame formatter, and intervals to change the look and feel. Frames advance every 1.5 seconds in private chats and every 4 seconds in groups. Rate-limited edits honor Telegram's retry delay; other editing errors leave a static message until cleanup. Status-display failures do not prevent processing, and deletion failures are logged (so a message can remain if Telegram rejects cleanup).

# Staging

Use the same Compose setup and variable names as local hosting, with deployment-specific credentials and the deployed public HTTPS URL in the server's `.env` file. The container listens on port 8080, mapped to host port 9001. Without Compose, Docker can inject the same file using `--env-file ./src/LanguageTools.Server/.env` with `docker run`.

To point a Telegram bot at the server, run [`scripts/set-telegram-webhook.ps1`](scripts/set-telegram-webhook.ps1) in PowerShell. It prompts for the public domain and bot token, then registers `https://<domain>/api/telegram/webhook` with Telegram.

```powershell
.\scripts\set-telegram-webhook.ps1
```
