# LangHacks

## Local Secrets

The startup projects use the .NET configuration system. Secrets are loaded from
the shared .NET user-secrets store for local development, and from environment
variables in hosted environments such as Docker or GitHub Actions.

All projects share the same `UserSecretsId`:

```xml
<UserSecretsId>langhacks-dev-secrets</UserSecretsId>
```

Set local development secrets from the repository root:

```powershell
dotnet user-secrets set "OpenAI:ApiKey" "<openai-api-key>" --project .\src\LanguageTools.Telegram
dotnet user-secrets set "Telegram:BotToken" "<telegram-bot-token>" --project .\src\LanguageTools.Telegram
dotnet user-secrets set "Telegram:PublicBaseUrl" "https://localhost:7294" --project .\src\LanguageTools.Telegram
```

Because the startup projects share the same `UserSecretsId`, setting the values
through `LanguageTools.Telegram` also makes `OpenAI:ApiKey` available to
`LanguageTools.Reels.CLI` and future startup apps.

To inspect the local secret names without printing them from code:

```powershell
dotnet user-secrets list --project .\src\LanguageTools.Telegram
```

## Production Configuration

For environment variables, use .NET's double-underscore convention for nested
configuration keys:

```powershell
$env:OpenAI__ApiKey = "<openai-api-key>"
$env:Telegram__BotToken = "<telegram-bot-token>"
$env:Telegram__PublicBaseUrl = "https://example.com"
```

Required values:

- `OpenAI:ApiKey`: used by `LanguageTools.Reels.CLI` and `LanguageTools.Telegram`
- `Telegram:BotToken`: used only by `LanguageTools.Telegram`

Optional values:

- `Telegram:PublicBaseUrl`: public base URL used when the Telegram bot returns video view links
