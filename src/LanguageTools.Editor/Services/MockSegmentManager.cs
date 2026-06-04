using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using LanguageTools.Core.Models;
using LanguageTools.Editor.Models;

namespace LanguageTools.Editor.Services;

public class MockSegmentManager : SegmentManagerBase
{
    private readonly Random random = new();

    protected override async Task<string> ExtractAudio(Segment segment)
    {
        await PretendWork();
        return "foo";
    }

    protected override async Task<string> TranscribeAudio(string audioFile)
    {
        await PretendWork();
        return "foo";
    }

    protected override async Task<string> TranslateText(string transcript, Language language)
    {
        await PretendWork();
        return "foo";
    }

    private async Task PretendWork()
    {
        bool fail = random.Next(0, 10) > 8;
        await Task.Delay(random.Next(0, 5000));

        if (fail)
            throw new Exception();
    }
}