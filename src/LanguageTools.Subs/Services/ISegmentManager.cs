using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Services;

public delegate void SegmentEventHandler(Segment sender, SegmentState state);

public interface ISegmentManager
{
    public event SegmentEventHandler SegmentStateChanged;
    
    public IReadOnlyList<Segment> Segments => GetSegments()
        .OrderBy(s => s.StartTime).ToList();

    public void AddSegment(Segment segment);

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

    protected void RaiseSegmentStateChanged(Segment segment, SegmentState state);
    
    protected IEnumerable<Segment> GetSegments();
    
    protected Task<string> ExtractAudio(Segment segment);
    
    protected Task<string> TranscribeAudio(string audioFile);

    protected Task<string> TranslateText(string transcript, string language);
}