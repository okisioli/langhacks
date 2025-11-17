using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Services;

public delegate void SegmentEventHandler(Segment sender, SegmentState state);

// TODO should this be an interface or abstract class?
public abstract class SegmentManagerBase
{
    private readonly List<Segment> segments = new();
    
    public event SegmentEventHandler SegmentStateChanged;
    
    public IReadOnlyList<Segment> Segments => new List<Segment>(segments)
        .OrderBy(s => s.StartTime).ToList();

    public void AddSegment(Segment segment)
    {
        segments.Add(segment);
    }

    public async Task ProcessSegment(Segment segment, string language)
    {
        RaiseSegmentStateChanged(segment, SegmentState.Extracting);
        string audioFile = await ExtractAudio(segment);
        
        RaiseSegmentStateChanged(segment, SegmentState.Transcribing);
        string transcript = await TranscribeAudio(audioFile);
        segment.Transcript = transcript;
        
        RaiseSegmentStateChanged(segment, SegmentState.Translating);
        string translation = await TranslateText(transcript, language);
        segment.UpdateTranslation(language, translation);
        
        RaiseSegmentStateChanged(segment, SegmentState.Finished);
    }
    
    protected abstract Task<string> ExtractAudio(Segment segment);
    
    protected abstract Task<string> TranscribeAudio(string audioFile);

    protected abstract Task<string> TranslateText(string transcript, string language);
    
    private void RaiseSegmentStateChanged(Segment segment, SegmentState state)
    {
        SegmentStateChanged?.Invoke(segment, state);
    }
}