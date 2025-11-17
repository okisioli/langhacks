using System;

namespace LanguageTools.Subs.Services;

public interface IPlaybackService
{
    void Play();
    
    void Pause();
    
    void Load(Uri uri);
    
    TimeSpan Duration { get; }
    
    TimeSpan Position { get; set; }

    event EventHandler TimerTick;
    
    event EventHandler EndReached;
}