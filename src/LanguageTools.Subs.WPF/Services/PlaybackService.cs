using System;

namespace LanguageTools.Subs.WPF.Services;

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

    public double DurationMs { get; }

    public double PositionMs { get; set; }
    
    public event EventHandler TimerTick;

    public event EventHandler EndReached;
}