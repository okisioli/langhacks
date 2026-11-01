# LanguageTools

ASP.NET Core backend for Telegram and reel translation, with an independently hosted static frontend.

## Server development

Requires Docker Compose, or .NET 10 plus FFmpeg and yt-dlp on PATH for direct runs.

```powershell
Copy-Item ./src/LanguageTools.Server/.env.example ./src/LanguageTools.Server/.env
docker compose -f ./src/LanguageTools.Server/docker-compose.yml up --build
```

Set `OpenAI__ApiKey`, `Telegram__BotToken`, and `Frontend__PublicBaseUrl` in `.env`. The frontend URL is used for Telegram player links and its origin is allowed by CORS. For local development use `http://localhost:9002`; for hosting use the actual frontend HTTPS URL, including any path prefix. Optional `Frontend__AdditionalOrigins__0`, `__1`, etc. allow other frontend origins (scheme, host and port, without paths or trailing slashes). This replaces the old `Telegram__PublicBaseUrl` setting.

The server listens on host port 9001 (container port 8080). Point the Cloudflare tunnel at `http://localhost:9001`. For `dotnet run`, provide the same settings through process environment variables; ASP.NET does not load `.env` itself.

```powershell
dotnet build ./src/LanguageTools.Server/LanguageTools.Server.csproj -m:1
```

## Static frontend

`src/LanguageTools.Server.Frontend` contains plain HTML, JavaScript, CSS, and sample media. There is no .NET project, package installation, or frontend build step. Publish the directory contents to ChatGPT Sites or another static host that serves `index.html` and `view.html`.

Set `apiBaseUrl` in `src/LanguageTools.Server.Frontend/config.js` to the backend's HTTPS URL (your Cloudflare tunnel URL). This is public configuration; never put API keys or the bot token here. Asset links are relative so the frontend can also be hosted under a path prefix.

For an optional local preview, serve that directory with any static HTTP server on port 9002. If Python is already installed:

```powershell
python -m http.server 9002 --directory ./src/LanguageTools.Server.Frontend
```

Open `http://localhost:9002` (not the HTML file directly). The checked-in frontend config targets `http://localhost:9001`. Set `Frontend__PublicBaseUrl=http://localhost:9002` on the backend. No site has been provisioned or deployed by this change.

## Translation API and media

`POST /api/reels/translate` accepts JSON `{ "url": "https://...", "language": "English" }`. The language defaults to English. Success returns `{ "playerUrl": "https://frontend/view.html?...", "videoUrl": "/public/<id>.mp4", "subtitleUrl": "/public/<id>.translated.vtt", "language": "English" }`. Media paths are relative to the backend; the player URL points to the frontend. Validation errors return 400, busy responses 429, and processing failures 422, with `{ "error": "..." }`.

The static player loads generated MP4 and WebVTT files from the backend's `/public` directory. CORS covers both API and media requests; anonymous cross-origin playback allows subtitles to load. The backend no longer serves Razor pages or frontend assets. Old `/api/telegram/view` links are no longer served; new Telegram results link to the frontend's `view.html`.

Requests remain open while yt-dlp, transcription, translation and subtitle conversion run. The tunnel/proxy timeout must accommodate several minutes. Up to two web translations run concurrently; Telegram retains its per-chat limit. This endpoint remains anonymous and CORS is not authentication or a usage quota. Generated files remain in the server's public output directory with the existing storage lifetime; this split adds no durable storage or expiry policy.

## Landing-page assets

The landing-page conversation mock is defined in `src/LanguageTools.Server.Frontend/conversation-effect.js`. Message IDs start at zero; voice messages include their recording duration in seconds, and other messages omit it. Each message has a `file` string: voice messages specify their asset URL, and other messages use an empty string. An empty voice file falls back to `./voice1.mp4`, `./voice2.mp4`, etc., in voice-message order. Waveforms remain illustrative; playback progress uses the actual file length.

Below 64rem, the hero overlays the conversation on a 150vh page. In `src/LanguageTools.Server.Frontend/variables.css`, `--mobile-page-height` sets the page height, `--mobile-hero-top-margin` sets the hero's top margin (default: 3rem), and `--mobile-hero-gradient-tail` controls how far its soft background gradient extends below the hero (default: 18rem).

Mobile starts with the first four messages already visible, then messages arrive one at a time after a two-second pause. The stack slides at `--mobile-conversation-speed` pixels per second (default: 300), with a 12px gap between messages; longer messages take longer to slide into place at the same speed. The incoming fade lasts at most as long as its slide. Messages enter from the page's bottom fade and are removed only once fully above the top; removal preserves the position of the remaining messages. Offscreen voice messages can finish playing, with retained history and timestamps bounded to 50 messages. Reduced motion shows a static conversation. Desktop keeps its timed message transitions.

In `src/LanguageTools.Server.Frontend/variables.css`, `--conversation-word-transition-chance` sets the percentage chance that each new message toggles a location word between Latin and Cyrillic (default: 20). `--conversation-word-kyiv-share` sets Kyiv's share of those triggers (default: 50); the rest toggle Ukraine. Both values range from 0 to 100. These toggles use the same fade as hovering and retain their new text until another toggle or hover changes it.

The three sample voice assets are checked into `src/LanguageTools.Server.Frontend` as mono AAC audio in MP4 containers. They were synthesized with OpenAI `gpt-4o-mini-tts` and contain AI-generated voices:

| Asset | Voice | Spoken text | Duration |
| --- | --- | --- | --- |
| `voice1.mp4` | Female Ukrainian (`marin`) | Скільки коштує піца пепероні? | 2.6 s |
| `voice2.mp4` | Female Ukrainian (`marin`) | All five Ukrainian alternatives from message 7, in order, without spoken list numbers | 15 s |
| `voice3.mp4` | Male English (`cedar`) | When does the metro close? | 2.15 s |

# Reel translation

The landing page's **Translate a reel** button opens a dialog. Paste a public reel URL, choose a subtitle language (English by default), and click **Translate**. The searchable picker includes ISO 639-1 language names, local SVG flags for common choices, and accepts other language names. These are suggestions rather than a guaranteed model-support list; translation quality varies by language.

The web API and Telegram command share `ReelSubmissionService`: yt-dlp downloads the MP4, Whisper transcribes it with timestamps, the translation service translates subtitles, and FFmpeg converts them to WebVTT. The static player appears inside the dialog. Keep the page open to receive the result; closing the dialog does not cancel processing.

# Telegram commands

`/reel https://example.com/video` downloads a public video and returns a player link with translated subtitles. Pasting a URL by itself only prompts you to use `/reel`; it does not download or translate the video. Missing or invalid `/reel` URLs receive usage instructions. Reel URLs must use HTTP or HTTPS.

`/to Ukrainian` sets the target language (language names may contain spaces). Text, voice messages, and video notes become the original input for subsequent commands. `/alt` generates alternatives from that input's translation, and repeating `/alt` generates new variants from the same translation. `/speak` reads the latest translation or all of the latest alternatives. Changing `/to` keeps the original input but clears the previous translation and alternatives: the next `/speak` or `/alt` silently translates the original input into the new language first. Before any input has been translated, these commands ask for a text or voice message. Conversation state is held in memory and resets when the server restarts. While a request is being processed, additional requests receive a “Please wait” response and must be retried after it finishes.

# Telegram working message

Each accepted Telegram request gets a quiet reply showing `Please wait [▯▯▯▯▯]`. The same message is edited to fill the five blocks and empty them again while processing continues. This is an activity animation, not a completion percentage. The message is deleted after the response is sent or processing fails. Additional requests while busy still receive the existing “Please wait” response and must be retried once the original operation finishes.

The effect is isolated in `src/LanguageTools.Server/Services/Telegram/TelegramWorkingMessageService.cs`. Edit its label, block characters, bar width, frame formatter, and intervals to change the look and feel. Frames advance every 1.5 seconds in private chats and every 4 seconds in groups. Rate-limited edits honor Telegram's retry delay; other editing errors leave a static message until cleanup. Status-display failures do not prevent processing, and deletion failures are logged (so a message can remain if Telegram rejects cleanup).

# Staging

Use the same Compose setup and variable names as local hosting, with deployment-specific credentials and `Frontend__PublicBaseUrl` set to the deployed frontend HTTPS URL. Set the backend HTTPS URL separately in the frontend's `config.js`. The container listens on port 8080, mapped to host port 9001. Without Compose, Docker can inject the same file using `--env-file ./src/LanguageTools.Server/.env` with `docker run`.

To point a Telegram bot at the server, run [`scripts/set-telegram-webhook.ps1`](scripts/set-telegram-webhook.ps1) in PowerShell. It prompts for the public domain and bot token, then registers `https://<domain>/api/telegram/webhook` with Telegram.

```powershell
.\scripts\set-telegram-webhook.ps1
```
