$domain = (Read-Host "Public domain name (for example, myserver.apps.example.com)").Trim()
$botToken = (Read-Host "Paste the Telegram bot token").Trim()

if ([string]::IsNullOrWhiteSpace($domain)) {
    throw "A public domain name is required."
}

if ([string]::IsNullOrWhiteSpace($botToken)) {
    throw "A Telegram bot token is required."
}

if ($domain -notmatch '^https?://') {
    $domain = "https://$domain"
}

$publicUrl = $domain.TrimEnd('/')
$webhookUrl = "$publicUrl/api/telegram/webhook"
$telegramApiUrl = "https://api.telegram.org/bot$botToken/setWebhook"

Invoke-RestMethod -Method Post -Uri $telegramApiUrl -Body @{ url = $webhookUrl }
