using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Core.Models;
using LanguageTools.Editor.Models;
using LanguageTools.Editor.Services;

namespace LanguageTools.Editor.ViewModels;

public partial class MainViewModel : ObservableObject
{
    #if DEBUG
    public MainViewModel() : this(null, null, null, null)
    {
        // for XAML preview
    }
    #endif

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowPlayButton))]
    [NotifyCanExecuteChangedFor(nameof(PlayCommand))]
    private bool isFileLoaded;
    
    public TimelineViewModel Timeline { get; }

    private readonly IFileManagerService fileManagerService;
    private readonly IPlaybackService playbackService;
    private readonly SegmentManagerBase segmentManager;

    /// <inheritdoc/>
    public MainViewModel(TimelineViewModel timelineViewModel,
        IFileManagerService fileManagerService,
        IPlaybackService playbackService,
        SegmentManagerBase segmentManager)
    {
        this.segmentManager = segmentManager;
        this.fileManagerService = fileManagerService;
        this.playbackService = playbackService;
        fileManagerService.IsFileLoadedChanged += FileManagerService_IsFileLoadedChanged;
        playbackService.EndReached += PlaybackService_EndReached;
        
        Timeline = timelineViewModel;
        Timeline.PropertyChanged += Timeline_PropertyChanged;
    }

    public bool ShowPlayButton => fileManagerService.IsFileLoaded && !Timeline.IsPlaying;

    public async Task CommitSegment(bool isSilence)
    {
        // TODO disable too short segments
        // TODO prevent adding a segment overlapping with another

        var segment = segmentManager
            .CreateNextSegment(Timeline.CurrentProgress, isSilence);

        if (isSilence)
            return;

        var languages = Timeline.Tracks
            .Where(t => t.Language is not null)
            .Select(t => t.Language);

        try
        {
            await segmentManager.TranscribeSegment(segment, false);

            foreach (var language in languages)
                await segmentManager.TranslateSegment(segment, language, false);
        }
        catch (Exception ex)
        {
            segment.HasError = true;
        }

        // TODO if not gonna translate (just transcribe for def.track,
        // set State to Success
    }
    
    // TODO retry is not called
    public void RetrySegment(Segment segment, Language language)
    {
        segmentManager.TranscribeSegment(segment, false)
            .ContinueWith(_ => segmentManager.TranslateSegment(segment, language, false));
    }

    public void Shutdown()
    {
        Timeline.Shutdown();
    }

    [RelayCommand]
    private void OpenFile()
    {
        fileManagerService.LoadFile(string.Empty);
    }
    
    [RelayCommand]
    private void Play()
    {
        if (!IsFileLoaded)
            return;
        
        if (playbackService.IsPlaying)
            playbackService.Pause();
        else
            playbackService.Play();
    }
    
    private void FileManagerService_IsFileLoadedChanged()
    {
        // TODO make Laad async (or add a loaded event there)
        playbackService.Load(fileManagerService.CurrentFile);
        IsFileLoaded = true;
    }
    
    private void PlaybackService_EndReached(object sender, EventArgs e)
    {
        // TODO ask if last segment should be silence
        CommitSegment(false);
    }
    
    private void Timeline_PropertyChanged(object sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(TimelineViewModel.IsPlaying))
            OnPropertyChanged(nameof(ShowPlayButton));
    }
}