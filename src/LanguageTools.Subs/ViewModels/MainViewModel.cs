using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LanguageTools.Subs.Models;
using LanguageTools.Subs.Services;

namespace LanguageTools.Subs.ViewModels;

public partial class MainViewModel : ObservableObject
{
    #if DEBUG
    public MainViewModel() : this(null, null, null, null)
    {
        // for XAML preview
    }
    #endif

    public TimelineViewModel Timeline { get; }
    
    [ObservableProperty]
    private Segment selectedSegment;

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

    public void CommitSegment(bool isSilence)
    {
        // TODO disable too short segments
        // TODO prevent adding a segment overlapping with another

        foreach (var track in Timeline.Tracks)
        {
            var segment = segmentManager.CreateNextSegment(Timeline.CurrentProgress, isSilence, track.Language);
            _ = segmentManager.ProcessSegment(segment);
        }
    }
    
    public void RetrySegment(Segment segment)
    {
        _ = segmentManager.ProcessSegment(segment);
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

    protected override void OnPropertyChanged(PropertyChangedEventArgs e)
    {
        base.OnPropertyChanged(e);

        if (e.PropertyName == nameof(SelectedSegment))
        {
            Timeline.CurrentProgress = SelectedSegment.StartTime;
        }
    }
    
    private void FileManagerService_IsFileLoadedChanged()
    {
        playbackService.Load(new Uri(fileManagerService.CurrentFilePath));
        OnPropertyChanged(nameof(ShowPlayButton));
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