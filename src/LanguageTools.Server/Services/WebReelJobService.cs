using System;
using System.Collections.Concurrent;
using System.Diagnostics.CodeAnalysis;
using System.Threading;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Hosting;

namespace LanguageTools.Server.Services;

public sealed class WebReelJobService(ReelSubmissionService reels, IMemoryCache cache) : BackgroundService
{
    private const int WebConcurrency = 2;
    private static readonly TimeSpan ResultLifetime = TimeSpan.FromMinutes(30);
    private readonly SemaphoreSlim slots = new(WebConcurrency);
    private readonly ConcurrentDictionary<Guid, ReelJob> running = new();
    private readonly Channel<Submission> queue = Channel.CreateUnbounded<Submission>();

    public bool TrySubmit(string url, string language, [NotNullWhen(true)] out ReelJob? job)
    {
        job = null;
        if (!slots.Wait(0))
            return false;

        var accepted = new ReelJob();
        running[accepted.Id] = accepted;
        if (!queue.Writer.TryWrite(new Submission(accepted, url, language)))
        {
            running.TryRemove(accepted.Id, out _);
            slots.Release();
            return false;
        }

        job = accepted;
        return true;
    }

    public ReelJobSnapshot? Find(Guid id) =>
        running.TryGetValue(id, out ReelJob? job) ? job.Snapshot : cache.Get<ReelJobSnapshot>(id);

    protected override Task ExecuteAsync(CancellationToken stoppingToken) =>
        Task.WhenAll(RunWorkerAsync(stoppingToken), RunWorkerAsync(stoppingToken));

    public override Task StopAsync(CancellationToken cancellationToken)
    {
        queue.Writer.TryComplete();
        return base.StopAsync(cancellationToken);
    }

    private async Task RunWorkerAsync(CancellationToken stoppingToken)
    {
        await foreach (Submission submission in queue.Reader.ReadAllAsync(stoppingToken))
        {
            try
            {
                await reels.RunAsync(submission.Job, submission.Url, submission.Language);
                cache.Set(submission.Job.Id, submission.Job.Snapshot, ResultLifetime);
            }
            finally
            {
                running.TryRemove(submission.Job.Id, out _);
                slots.Release();
            }
        }
    }

    private sealed record Submission(ReelJob Job, string Url, string Language);
}
