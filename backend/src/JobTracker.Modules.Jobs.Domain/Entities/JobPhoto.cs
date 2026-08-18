using JobTracker.Shared.Primitives;

namespace JobTracker.Modules.Jobs.Domain.Entities;

public sealed class JobPhoto : Entity<Guid>
{
    internal JobPhoto()
    {
        Url = string.Empty;
    }

    private JobPhoto(Guid id, string url, DateTime capturedAt, string? caption)
    {
        Id = id;
        Url = url;
        CapturedAt = capturedAt;
        Caption = caption;
    }

    public string Url { get; private set; }
    public DateTime CapturedAt { get; private set; }
    public string? Caption { get; private set; }

    internal static JobPhoto Create(string url, DateTime capturedAt, string? caption = null) =>
        new(Guid.NewGuid(), url, capturedAt, caption);
}
