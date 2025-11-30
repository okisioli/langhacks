using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Services;

public abstract class SegmentManagerBase
{
    private int segmentIndex;
    
    // TODO replace with a dedicated class (LanguageTrack) ?
    private readonly Dictionary<Language, List<Segment>> segments = new();
    
    public event Action<Segment> SegmentAdded; 
    
    public event Action<Segment> SegmentStateChanged;

    public event Action<(Segment, Exception)> ProcessingError;
    
    public IReadOnlyList<Segment> GetSegments(Language language)
    {
        if (!segments.ContainsKey(language))
            throw new KeyNotFoundException($"Language {language} was not added.");
        
        return new List<Segment>(segments[language])
            .OrderBy(s => s.StartTime)
            .ToList();
    }

    public Segment CreateNextSegment(TimeSpan currentTime, bool isSilence)
    {
        // TODO review this
        var someLanguage = segments.Keys.FirstOrDefault();
        var lastSegment = GetSegments(someLanguage).LastOrDefault();
        
        var startTime = lastSegment?.EndTime ?? TimeSpan.FromSeconds(0);
        var endTime = currentTime;
        
        var segment = new Segment(segmentIndex)
        {
            StartTime = startTime,
            EndTime = endTime,
            IsSilence = isSilence,
        };

        segmentIndex++;
        
        foreach (var language in segments.Keys)
            segments[language].Add(segment);
        
        SegmentAdded?.Invoke(segment);
        return segment;
    }

    public async Task ProcessSegment(Segment segment, Language language)
    {
        if (segment.IsSilence)
            throw new ArgumentException("Segment is silence");

        try
        {
            OnSegmentStateChanged(segment, SegmentState.Extracting);
            string audioFile = await ExtractAudio(segment);

            OnSegmentStateChanged(segment, SegmentState.Transcribing);
            string transcript = await TranscribeAudio(audioFile);
            // TODO segment.Transcript = transcript;

            OnSegmentStateChanged(segment, SegmentState.Translating);
            string translation = await TranslateText(transcript, language);
            // TODO segment.TranslatedText = translation;

            OnSegmentStateChanged(segment, SegmentState.Finished);
        }
        
        catch (Exception ex)
        {
            OnSegmentStateChanged(segment, SegmentState.Error);
            ProcessingError?.Invoke((segment, ex));
        }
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