using System;
using System.Timers;

namespace LanguageTools.Subs.Services;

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
        Position += TimeSpan.FromMilliseconds(timer.Interval);
        TimerTick?.Invoke(this, EventArgs.Empty);
        
        if (Position >= Duration)
        {
            Pause();
            Position = Duration;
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

    public TimeSpan Duration => duration;

    public TimeSpan Position { get; set; }

    public event EventHandler TimerTick;

    public event EventHandler EndReached;
}