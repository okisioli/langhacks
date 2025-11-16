using System;
using System.Diagnostics;
using System.Timers;

namespace LanguageTools.Subs.WPF.Services;

public class MockPlaybackService : IPlaybackService
{
    private readonly TimeSpan duration;
    private readonly Stopwatch stopwatch = new();
    private readonly Timer timer = new() { Interval = 30 };

    public MockPlaybackService(TimeSpan duration)
    {
        this.duration = duration;
        timer.Elapsed += Timer_Elapsed;
    }

    private void Timer_Elapsed(object sender, ElapsedEventArgs e)
    {
        if (PositionMs >= duration.TotalMilliseconds)
        {
            Pause();
            EndReached?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Play()
    {
        stopwatch.Start();
        timer.Start();
    }

    public void Pause()
    {
        stopwatch.Stop();
        timer.Stop();
    }

    public void Load(Uri uri)
    {
        stopwatch.Reset();
    }

    public double DurationMs => duration.TotalMilliseconds;

    public double PositionMs
    {
        get => stopwatch.ElapsedMilliseconds;
        set => throw new NotImplementedException();
    }
    
    public event EventHandler EndReached;
}