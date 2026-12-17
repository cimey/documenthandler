using Models.Enums;

namespace Models.Inputs.Event;

public sealed record CreateEventRequest(
    string Title,
    EventType Type,
    string? Description,
    DateTimeOffset EventDate,
    Guid? AssetId = null,
    DateOnly? DueDate = null,
    EventStatus Status = EventStatus.Active
);

public sealed record UpdateEventRequest(
    string Title,
    EventType Type,
    EventStatus Status,
    string? Description,
    DateTimeOffset EventDate
)
{
    private Guid? _assetId;
    private DateOnly? _dueDate;

    public DateOnly? DueDate
    {
        get => _dueDate;
        init
        {
            _dueDate = value;
            HasDueDate = true;
        }
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasDueDate { get; private set; }

    public Guid? AssetId
    {
        get => _assetId;
        init
        {
            _assetId = value;
            HasAssetId = true;
        }
    }

    [System.Text.Json.Serialization.JsonIgnore]
    public bool HasAssetId { get; private set; }
}

public sealed record CreateEventSubsectionRequest(
    string Title,
    string? Description
);

public sealed record UpdateEventSubsectionRequest(
    string Title,
    string? Description
);

public sealed record AttachFileToEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);

public sealed record DetachFileFromEventRequest(
    Guid DocumentId,
    Guid EventId,
    Guid? SubSectionId
);

public record CreateSubSectionRequest(
    Guid EventId,
    string Title,
    string? Description
);
