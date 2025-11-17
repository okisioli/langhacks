using System;

namespace LanguageTools.Subs.Services;

public interface IPlaybackService
{
    void Play();
    
    void Pause();
    
    void Load(Uri uri);
    
    double DurationMs { get; }
    
    double PositionMs { get; set; }

    event EventHandler TimerTick;
    
    event EventHandler EndReached;
}