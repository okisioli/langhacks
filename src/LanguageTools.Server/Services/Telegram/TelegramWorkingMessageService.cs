using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Telegram.Bot;
using Telegram.Bot.Exceptions;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace LanguageTools.Server.Services.Telegram;

public sealed class TelegramWorkingMessageService(
    ITelegramBotClient botClient,
    ILogger<TelegramWorkingMessageService> logger)
{
    // Look and feel: this bar indicates activity, not measured completion.
    private const string Label = "Please wait";
    private const int BarWidth = 5;
    private const char FilledBlock = '▮';
    private const char EmptyBlock = '▯';
    private static readonly TimeSpan PrivateFrameInterval = TimeSpan.FromSeconds(1.5);
    private static readonly TimeSpan GroupFrameInterval = TimeSpan.FromSeconds(4);

    private static string FormatFrame(int frame)
    {
        int filled = frame <= BarWidth ? frame : BarWidth * 2 - frame;
        return $"{Label} [{new string(FilledBlock, filled)}{new string(EmptyBlock, BarWidth - filled)}]";
    }

    public async Task RunAsync(Message request, Func<Task> operation, Func<string?>? progressMessage = null)
    {
        Message? workingMessage = null;
        string initialText = progressMessage?.Invoke() ?? FormatFrame(0);
        try
        {
            workingMessage = await botClient.SendMessage(request.Chat.Id, initialText,
                replyParameters: new ReplyParameters
                {
                    MessageId = request.Id,
                    AllowSendingWithoutReply = true
                },
                disableNotification: true);
        }
        catch (Exception exception)
        {
            // Status display must never prevent the requested operation from running.
            logger.LogWarning(exception, "Could not show working message in chat {ChatId}", request.Chat.Id);
        }

        using var animationCancellation = new CancellationTokenSource();
        Task animation = workingMessage is null
            ? Task.CompletedTask
            : AnimateAsync(workingMessage, request.Chat.Type == ChatType.Private
                ? PrivateFrameInterval : GroupFrameInterval, initialText, progressMessage, animationCancellation.Token);

        try
        {
            await operation();
        }
        finally
        {
            // Wait for any edit to finish before deleting, so it cannot race with cleanup.
            await animationCancellation.CancelAsync();
            await animation;
            if (workingMessage is not null)
                await DeleteAsync(workingMessage);
        }
    }

    private async Task AnimateAsync(Message message, TimeSpan interval, string lastText,
        Func<string?>? progressMessage, CancellationToken cancellationToken)
    {
        int frame = 1;
        try
        {
            while (true)
            {
                await Task.Delay(interval, cancellationToken);
                string? text = progressMessage is null ? FormatFrame(frame) : progressMessage();
                if (text is null || text == lastText)
                    continue;

                try
                {
                    await botClient.EditMessageText(message.Chat.Id, message.Id, text,
                        cancellationToken: cancellationToken);
                    lastText = text;
                    frame = (frame + 1) % (BarWidth * 2);
                }
                catch (ApiRequestException exception) when (exception.ErrorCode == 429
                    && exception.Parameters?.RetryAfter is > 0)
                {
                    await Task.Delay(TimeSpan.FromSeconds(exception.Parameters.RetryAfter.Value), cancellationToken);
                }
            }
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
        }
        catch (Exception exception)
        {
            // Leave a static status message if editing fails; completion will still remove it.
            logger.LogWarning(exception, "Could not animate working message in chat {ChatId}", message.Chat.Id);
        }
    }

    private async Task DeleteAsync(Message message)
    {
        try
        {
            try
            {
                await botClient.DeleteMessage(message.Chat.Id, message.Id);
            }
            catch (ApiRequestException exception) when (exception.ErrorCode == 429
                && exception.Parameters?.RetryAfter is > 0)
            {
                await Task.Delay(TimeSpan.FromSeconds(exception.Parameters.RetryAfter.Value));
                await botClient.DeleteMessage(message.Chat.Id, message.Id);
            }
        }
        catch (Exception exception)
        {
            logger.LogWarning(exception, "Could not delete working message {MessageId} in chat {ChatId}",
                message.Id, message.Chat.Id);
        }
    }
}
