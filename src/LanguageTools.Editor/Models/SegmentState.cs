namespace LanguageTools.Editor.Models;

public enum SegmentState
{
    Idle,
    Extracting,
    Transcribing,
    Translating,
    Finished,
    Error, // TODO remove?
}