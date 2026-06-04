## Development

Set local development secrets from the repository root:

```powershell
dotnet user-secrets set "OpenAI:ApiKey" "<openai-api-key>" --project .\src\LanguageTools.Server
dotnet user-secrets set "Telegram:BotToken" "<telegram-bot-token>" --project .\src\LanguageTools.Server
dotnet user-secrets set "LangHacks:PublicBaseUrl" "https://localhost:7294" --project .\src\LanguageTools.Server
```

All projects share the same `UserSecretsId`:

```xml
<UserSecretsId>langhacks-dev-secrets</UserSecretsId>
```

...therefore setting it for one project makes it available to all of them (CLI, and any future startup apps)

To inspect the local secret names without printing them from code:

```powershell
dotnet user-secrets list --project .\src\LanguageTools.Server
```
