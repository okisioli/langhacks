using System;

namespace LanguageTools.Subs.WPF.Services;

public interface IPlaybackService
{
    void Play();
    
    void Pause();
    
    void Load(Uri uri);
    
    double PositionMs { get; set; }
    
    event EventHandler EndReached;
}