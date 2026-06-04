using System;

namespace LanguageTools.Editor.Services;

public class PlaybackService : IPlaybackService
{
    public PlaybackService()
    {
        // var provider = new VlcNativePlayerProvider();
        // var wrapper = new VlcPlayerWrapper();
        // var vlcPlayer = provider.GetNativePlayer(wrapper);
        // TODO add vlcPlayer as a child to LibVLC WPF controls
    }
    
    public void Play()
    {
        throw new NotImplementedException();
    }

    public void Pause()
    {
        throw new NotImplementedException();
    }

    public void Load(Uri uri)
    {
        throw new NotImplementedException();
    }

    public TimeSpan Duration { get; }

    public TimeSpan Position { get; set; }
    
    public bool IsPlaying { get; set; }
    
    public event EventHandler IsPlayingChanged;

    public event EventHandler TimerTick;

    public event EventHandler EndReached;
}