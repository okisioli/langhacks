# LNGHX

An ASP.NET Core playground for using LLM APIs for all sorts of simple, yet **fun experiments around language and translation**, including:
- A Telegram bot that **translates text and voice**, provides alternatives and speaks
- A web UI for adding **subtitles to social media video** (actually, the bot does that too)
- In-progress toggles for different "styles" of transcripts (and different sources of truth) based on the type of content (movie trailer, karaoke, street conversation)
- A very alpha WIP desktop UI for all of the above

## 🚀 Try it out

- [Open the web app](https://apps-lnghx.okisioli.xyz) to translate videos
- Message [@LangHacksBot](https://telegram.me/LangHacksBot) directly
- Try out the CLI tool (coming soon)

> 💡 Tip: On **Telegram**, type `/` to see the list of available commands.

## 💾 Development

### 🏁 Getting started

A few steps to get up and running. This is for starting up the ASP.NET Core Server. Telegram integration is optional (see below), and the desktop apps are intentionally left out for now.

The server requires the following environment variables to operate:
   - `OpenAI__ApiKey` - your API key for OpenAI calls
   - `Telegram__BotToken` - token of your Telegram bot (optional, see below)
   - `Server__PublicBaseUrl` - leave the default for local development / playback

You have several options on how to provide them and/or how to start the app.

#### Docker Compose
1. Copy `.env.example` into `.env` and fill out the values
2. Start the container with `docker compose up` from the `src/LanguageTools.Server` folder

#### Local build and run

1. **Set the environment variables** mentioned above , for example using [dotnet user-secrets](https://learn.microsoft.com/en-us/aspnet/core/security/app-secrets).
2. **Install the dependencies** and make sure they're **available on your PATH**
   - [FFmpeg](https://github.com/ffmpeg/ffmpeg) to split out audio from video
   - [yt-dlp](github.com/yt-dlp/yt-dlp) to get the video in the first place
3. Execute `dotnet run` from the "Server" project (or just launch/debug from your favorite IDE)

No matter the path chosen above, the app should now be up and running at 👉 [localhost:9001](http://localhost:9001).

### 💬 Connect with Telegram (Optional)

To use Telegram as the UI for the app, a "target" bot needs to be registered on the platform. No shared dev bot is provided, you need to create your own. Pick any (unique) name you like; you can dispose of the bot later.

#### Set up a Telegram bot

1. Message Telegram's [@BotFather](https://telegram.me/BotFather) and take note of the provided token
2. Assign the token as an `Telegram__BotToken` environment variable

#### Set up an HTTPS tunnel

The app's Telegram webhook needs to be reachable over HTTPS. If running locally, you have two options:
- A free [ngrok](ngrok.com) tunnel (simpler)
- A free CloudFlare tunnel using [cloudflared](github.com/cloudflare/cloudflared) (recommended)

> _Note:_ Both are temporary unless you own a domain that can be routed long-term.

1. Set up a tunnel and forward it to `http://localhost:9001` - now Telegram can talk to us
2. Update `Server__PublicBaseUrl` to the **_tunnel's public address_** for video playback

#### Point the bot our way

Run the following PowerShell script, which will ask you for the hostname. Use the public HTTPS URL (your tunnel) and the script will point the bot to our `/api/telegram/webhook` endpoint.

```powershell
./scripts/set-telegram-webhook.ps1
```

It might take a couple of seconds for the connection to take effect. Then, in Telegram, you can type `/` to see the list of available commands. From this point onwards, the bot should be responding and forwarding your requests and responses through the app.

### 🚧 Dev notes

#### Logging

Currently, the program outputs its log into the following file targets, all located under `logs/` relative to the server binaries:

- `app.log` - Application events at `Info` and above, plus errors and fatal events from any logger
- `app.debug.log` - Application and `System.*` events at `Trace` and above
- `server.log` - ASP.NET Core events at `Info` and above
