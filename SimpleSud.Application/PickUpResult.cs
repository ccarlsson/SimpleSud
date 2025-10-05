namespace SimpleSud.Application;

public enum PickUpStatus
{
    NoneAvailable,
    PickedAll,
    NotFound,
    PickedOne
}

public readonly record struct PickUpResult(
    PickUpStatus Status,
    int Count = 0,
    string? Description = null)
{
    public bool IsSuccess => Status is PickUpStatus.PickedAll or PickUpStatus.PickedOne;
}
