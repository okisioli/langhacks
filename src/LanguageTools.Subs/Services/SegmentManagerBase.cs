using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Services;

public abstract class SegmentManagerBase
{
    private int segmentIndex;
    
    private readonly List<LanguageTrack> languageTracks = new();
    
    public IReadOnlyList<LanguageTrack> LanguageTracks => languageTracks;
    
    private LanguageTrack DefaultTrack { get; }
    
    public event Action<Segment> SegmentAdded; 
    
    public event Action<Segment> SegmentStateChanged;

    public event Action<(Segment, Exception)> ProcessingError;
    
    public SegmentManagerBase()
    {
        // Add default (original) language
        DefaultTrack = new LanguageTrack(null);
        languageTracks.Add(DefaultTrack);
        
#if DEBUG
        // TODO REMOVE
        languageTracks.Add(new LanguageTrack(Language.English));
        languageTracks.Add(new LanguageTrack(Language.Czech));
#endif
    }

    public void AddLanguageTrack(Language language)
    {
        languageTracks.Add(new LanguageTrack(language));
        Debug.WriteLine($"SegmentManagerBase AddLanguageTrack: {language}");
    }
    
    public IReadOnlyList<Segment> GetSegments(Language language)
    {
        var languageTrack = languageTracks.FirstOrDefault(s => s.Language == language);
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

        OnSegmentStateChanged(segment, SegmentState.Extracting);
        string audioFile = await ExtractAudio(segment);

        OnSegmentStateChanged(segment, SegmentState.Transcribing);
        string transcript = await TranscribeAudio(audioFile);
        DefaultTrack.SegmentsInternal.Add(segment, transcript);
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
            return;
        }

        try
        {
            string transcript = DefaultTrack.SegmentsInternal[segment];

            OnSegmentStateChanged(segment, SegmentState.Translating);
            string translation = await TranslateText(transcript, language);
            // TODO segment.TranslatedText = translation;

            OnSegmentStateChanged(segment, SegmentState.Finished);
            Debug.WriteLine($"SegmentManagerBase TranslateSegment: DONE");
        }
        
        catch (Exception ex)
        {
            OnSegmentStateChanged(segment, SegmentState.Error);
            ProcessingError?.Invoke((segment, ex));
        }
    }

    private bool IsTranscribed(Segment segment)
    {
        return DefaultTrack.SegmentsInternal.ContainsKey(segment) 
            && DefaultTrack.SegmentsInternal[segment] != null;
    }

    private bool IsTranslated(Segment segment, Language language)
    {
        var track = LanguageTracks.FirstOrDefault(s => s.Language == language);
        
        if (track == null)
            return false;
        
        string translation = DefaultTrack.SegmentsInternal[segment];
        return translation != null;
    }
    
    protected abstract Task<string> ExtractAudio(Segment segment);
    
    protected abstract Task<string> TranscribeAudio(string audioFile);

    protected abstract Task<string> TranslateText(string transcript, Language language);
    
    private void OnSegmentStateChanged(Segment segment, SegmentState state)
    {
        segment.State = state;
        SegmentStateChanged?.Invoke(segment);
    }
}