using System;
using System.Diagnostics;
using System.Timers;

namespace LanguageTools.Subs.WPF.Services;

public class MockPlaybackService : IPlaybackService
{
    private readonly TimeSpan duration;
    private readonly Timer timer = new() { Interval = 33 };

    public MockPlaybackService(TimeSpan duration)
    {
        this.duration = duration;
        timer.Elapsed += Timer_Elapsed;
    }

    private void Timer_Elapsed(object sender, ElapsedEventArgs e)
    {
        PositionMs += timer.Interval;
        TimerTick?.Invoke(this, EventArgs.Empty);
        
        if (PositionMs >= duration.TotalMilliseconds)
        {
            Pause();
            PositionMs = duration.TotalMilliseconds;
            EndReached?.Invoke(this, EventArgs.Empty);
        }
    }

    public void Play()
    {
        timer.Start();
    }

    public void Pause()
    {
        timer.Stop();
    }

    public void Load(Uri uri)
    {
    }

    public double DurationMs => duration.TotalMilliseconds;

    public double PositionMs { get; set; }

    public event EventHandler TimerTick;

    public event EventHandler EndReached;
}