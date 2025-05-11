using котушки.Services.Interfaces;

namespace котушки.Services;

public class DummyMediaIdService : IMediaIdService
{
    public MediaId GetMediaId(string contentUrl)
    {
        return new MediaId(Guid.NewGuid().ToString(), contentUrl);
    }
}