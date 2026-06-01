namespace Shared.Domain.Dtos;


public sealed class BulkOperationFailure
{
    /// <summary>Human-readable identifier (e.g. "Color: Red, Size: XL")</summary>
    public string Identifier { get; }

    /// <summary>Why this specific item failed</summary>
    public string Reason { get; }

    /// <summary>0-based index in the original request, if applicable</summary>
    public int? Index { get; }

    public BulkOperationFailure(string identifier, string reason, int? index = null)
    {
        Identifier = identifier;
        Reason = reason;
        Index = index;
    }
}