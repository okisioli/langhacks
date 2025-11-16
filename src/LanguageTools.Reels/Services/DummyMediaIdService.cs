using System;
using LanguageTools.Reels.Services.Interfaces;

namespace LanguageTools.Reels.Services;

public class DummyMediaIdService : IMediaIdService
{
    public MediaId GetMediaId(string contentUrl)
    {
        return new MediaId(Guid.NewGuid().ToString(), contentUrl);
    }
}