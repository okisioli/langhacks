using System;
using System.Threading;
using System.Threading.Tasks;

namespace LanguageTools.Server.Services;

public enum ReelJobStage
{
    Queued,
    Downloading,
    ExtractingAudio,
    Transcribing,
    Translating,
    Completed,
    Failed
}

public sealed record ReelJobSnapshot(
    ReelJobStage Stage, ReelTranslation? Result = null, string? Error = null)
{
    public string? ProgressMessage => Stage switch
    {
        ReelJobStage.Queued => "Waiting to process reel",
        ReelJobStage.Downloading => "Downloading video",
        ReelJobStage.ExtractingAudio => "Extracting audio",
        ReelJobStage.Transcribing => "Sending audio for transcription",
        ReelJobStage.Translating => "Translating",
        _ => null
    };
}

public sealed class ReelJob
{
    private readonly TaskCompletionSource<ReelJobSnapshot> completion =
        new(TaskCreationOptions.RunContinuationsAsynchronously);
    private ReelJobSnapshot snapshot = new(ReelJobStage.Queued);

    public Guid Id { get; } = Guid.NewGuid();

    public ReelJobSnapshot Snapshot => Volatile.Read(ref snapshot);

    public Task<ReelJobSnapshot> Completion => completion.Task;

    internal void Update(ReelJobSnapshot value)
    {
        Volatile.Write(ref snapshot, value);
        if (value.Stage is ReelJobStage.Completed or ReelJobStage.Failed)
            completion.TrySetResult(value);
    }
}
