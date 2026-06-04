using System;

namespace LanguageTools.Editor.Services;

public interface IPlaybackService
{
    void Play();
    
    void Pause();
    
    void Load(Uri uri);
    
    TimeSpan Duration { get; }
    
    TimeSpan Position { get; set; }
    
    bool IsPlaying { get; }

    event EventHandler IsPlayingChanged;
    
    event EventHandler TimerTick;
    
    event EventHandler EndReached;
}