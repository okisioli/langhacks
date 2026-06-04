using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Core.Models;
using LanguageTools.Editor.Models;

namespace LanguageTools.Editor.Services;

public abstract class SegmentManagerBase
{
    private int segmentIndex;
    
    private readonly List<LanguageTrack> languageTracks = new();
    
    public IReadOnlyList<LanguageTrack> LanguageTracks => languageTracks;
    
    private LanguageTrack DefaultTrack { get; }
    
    public event Action<Segment> SegmentAdded; 
    
    // TODO create EventArgs
    public event Action<SegmentStateEventArgs> SegmentStateChanged;

    public event Action<(Segment, Language?, Exception)> ProcessingError;
    
    public SegmentManagerBase()
    {
        // Add default (original) language
        DefaultTrack = new LanguageTrack(null);
        languageTracks.Add(DefaultTrack);
        
#if DEBUG
        // TODO REMOVE
        languageTracks.Add(new LanguageTrack(new Language
        {
            Code = "cs",
            Name = "Czech"
        }));
        languageTracks.Add(new LanguageTrack(new Language
        {
            Code = "en",
            Name = "English"
        }));
#endif
    }

    public void AddLanguageTrack(Language language)
    {
        languageTracks.Add(new LanguageTrack(language));
        Debug.WriteLine($"SegmentManagerBase AddLanguageTrack: {language}");
    }
    
    public IReadOnlyList<Segment> GetSegments(Language language)
    {
        var languageTrack = GetTrack(language);
        if (languageTrack == null)
            throw new KeyNotFoundException($"Language {language} was not added.");
        
        return new List<Segment>(languageTrack.Segments)
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public Segment CreateNextSegment(TimeSpan currentTime, bool isSilence)
    {
        // TODO review this
        var someLanguage = languageTracks.First();
        var lastSegment = someLanguage.Segments.LastOrDefault();
        
        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = currentTime;
        
        var segment = new Segment(segmentIndex)
        {
            StartTime = startTime,
            EndTime = endTime,
            IsSilence = isSilence,
        };

        segmentIndex++;
        DefaultTrack.SegmentsInternal.Add(segment, null);

        Debug.WriteLine($"SegmentManagerBase CreateNextSegment: {segment}, added to DefaultTrack");
        SegmentAdded?.Invoke(segment);
        return segment;
    }

    public async Task TranscribeSegment(Segment segment, bool force)
    {
        Debug.WriteLine($"SegmentManagerBase TranscribeSegment: {segment}");

        if (IsTranscribed(segment) && !force)
        {
            Debug.WriteLine($"SegmentManagerBase TranscribeSegment: ABORT");
            return;
        }

        OnSegmentStateChanged(segment, default, SegmentState.Extracting);
        string audioFile = await ExtractAudio(segment);

        OnSegmentStateChanged(segment, default, SegmentState.Transcribing);
        string transcript = await TranscribeAudio(audioFile);
        
        Debug.Assert(DefaultTrack.SegmentsInternal.ContainsKey(segment));
        DefaultTrack.SegmentsInternal[segment] = transcript;
        
        Debug.WriteLine($"SegmentManagerBase TranscribeSegment: DONE");
    }

    public async Task TranslateSegment(Segment segment, Language language, bool force)
    {
        Debug.WriteLine($"SegmentManagerBase TranslateSegment: {segment}; language={language}");
        
        if (segment.IsSilence)
            throw new ArgumentException("Segment is silence");
        if (!IsTranscribed(segment))
            throw new ArgumentException("Segment is not transcribed");
        if (LanguageTracks.All(s => s.Language != language))
            throw new KeyNotFoundException($"Language {language} was not added.");

        if (IsTranslated(segment, language) && !force)
        {
            Debug.WriteLine($"SegmentManagerBase TranscribeSegment: ABORT, already translated");
            OnSegmentStateChanged(segment, language, SegmentState.Finished);
            return;
        }

        try
        {
            string transcript = DefaultTrack.SegmentsInternal[segment];

            OnSegmentStateChanged(segment, language, SegmentState.Translating);
            string translation = await TranslateText(transcript, language);
            
            var track = GetTrack(language);
            track.SegmentsInternal.TryAdd(segment, null);
            track.SegmentsInternal[segment] = translation;

            OnSegmentStateChanged(segment, language, SegmentState.Finished);
            Debug.WriteLine($"SegmentManagerBase TranslateSegment: DONE");
        }
        
        catch (Exception ex)
        {
            OnSegmentStateChanged(segment, language, SegmentState.Error);
            ProcessingError?.Invoke((segment, language, ex));
        }
    }

    private bool IsTranscribed(Segment segment)
    {
        return DefaultTrack.SegmentsInternal.ContainsKey(segment) 
            && DefaultTrack.SegmentsInternal[segment] != null;
    }

    private bool IsTranslated(Segment segment, Language language)
    {
        var track = GetTrack(language);
        return track != null && track.SegmentsInternal.ContainsKey(segment)
            && track.SegmentsInternal[segment] != null;
    }
    
    private LanguageTrack GetTrack(Language track)
        => languageTracks.FirstOrDefault(t => t.Language == track);
    
    protected abstract Task<string> ExtractAudio(Segment segment);
    
    protected abstract Task<string> TranscribeAudio(string audioFile);

    protected abstract Task<string> TranslateText(string transcript, Language language);
    
    private void OnSegmentStateChanged(Segment segment, Language language, SegmentState state)
    {
        SegmentStateChanged?.Invoke(new SegmentStateEventArgs()
        {
            Segment = segment,
            Language = language,
            State = state
        });
    }
}