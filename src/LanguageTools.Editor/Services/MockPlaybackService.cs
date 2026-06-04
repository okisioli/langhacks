using System;
using System.Timers;

namespace LanguageTools.Editor.Services;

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
        IsPlaying = true;
        IsPlayingChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Pause()
    {
        timer.Stop();
        IsPlaying = false;
        IsPlayingChanged?.Invoke(this, EventArgs.Empty);
    }

    public void Load(Uri uri)
    {
    }

    public TimeSpan Duration => duration;

    public TimeSpan Position { get; set; }
    
    public bool IsPlaying { get; private set; }
    
    public event EventHandler IsPlayingChanged;

    public event EventHandler TimerTick;

    public event EventHandler EndReached;
}