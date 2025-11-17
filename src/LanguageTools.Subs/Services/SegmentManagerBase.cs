using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using LanguageTools.Subs.Models;

namespace LanguageTools.Subs.Services;

public abstract class SegmentManagerBase
{
    private readonly List<Segment> segments = new();
    
    public event Action<Segment> SegmentStateChanged;

    public event Action<(Segment, Exception)> ProcessingError;
    
    public IReadOnlyList<Segment> Segments => new List<Segment>(segments)
        .OrderBy(s => s.StartTime).ToList();

    public void AddSegment(Segment segment)
    {
        segments.Add(segment);
    }

    public async Task ProcessSegment(Segment segment, string language)
    {
        if (segment.IsSilence)
            throw new ArgumentException("Segment is silence");

        try
        {
            OnSegmentStateChanged(segment, SegmentState.Extracting);
            string audioFile = await ExtractAudio(segment);

            OnSegmentStateChanged(segment, SegmentState.Transcribing);
            string transcript = await TranscribeAudio(audioFile);
            segment.Transcript = transcript;

            OnSegmentStateChanged(segment, SegmentState.Translating);
            string translation = await TranslateText(transcript, language);
            segment.UpdateTranslation(language, translation);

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

    protected abstract Task<string> TranslateText(string transcript, string language);
    
    private void OnSegmentStateChanged(Segment segment, SegmentState state)
    {
        segment.State = state;
        SegmentStateChanged?.Invoke(segment);
    }
}