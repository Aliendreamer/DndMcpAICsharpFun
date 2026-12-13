namespace DndMcpAICsharpFun.Domain;

public enum IngestionStatus
{
    Pending,
    Processing,
    Failed,
    Duplicate,
    JsonIngested,
    EntitiesIngesting,
    EntitiesIngested,
}