using System;

namespace LanguageTools.Reels.Services;

public sealed class ReelProcessingStateChangedEventArgs(ReelProcessingState state) : EventArgs
{
    public ReelProcessingState State { get; } = state;
}
