# LangHacks agent instructions

## Observability and error handling

- When you encounter an unexpected error in LangHacks, add the distinct case to the **Example Errors** section of [the observability issue #44](https://github.com/okisioli/langhacks/issues/44) while its status is anything other than Done. Keep earlier examples. Update an existing example if the same failure recurs with new evidence.
- For each example, record what went wrong, which layer or provider failed, what the user should be told, and whether the maintainer should receive a critical alert. Capture the evidence needed to classify it reliably. For OpenAI, check the response body's error type and code as well as the HTTP status. For yt-dlp, check the process exit code and relevant terminal output. Keep secrets and sensitive user data out of examples.
- Use these examples when designing and testing consistent error classification, logging, user messages, and alert routing. Show the closest safe reason to the user. Reserve critical alerts for failures the maintainer can act on, such as invalid credentials or exhausted API credits. An expected rejection of one reel should be logged without a critical alert.
