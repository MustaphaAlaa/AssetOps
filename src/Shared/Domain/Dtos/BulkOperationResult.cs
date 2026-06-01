using System.Net;

namespace Shared.Domain.Dtos;


/// <summary>
/// Represents the outcome of a bulk operation where some items may succeed and others may fail.
/// Unlike <see cref="Result{T}"/>, this does not treat partial success as a failure.
/// </summary>
public sealed class BulkOperationResult<T>
{
    public List<T> Succeeded { get; } = [];
    public List<BulkOperationFailure> Failed { get; } = [];

    public bool HasFailures => Failed.Count > 0;
    public bool HasSuccesses => Succeeded.Count > 0;
    public bool IsFullSuccess => HasSuccesses && !HasFailures;
    public bool IsFullFailure => !HasSuccesses && HasFailures;
    public bool IsPartialSuccess => HasSuccesses && HasFailures;

    public int TotalAttempted => Succeeded.Count + Failed.Count;

    private BulkOperationResult() { }

    public static BulkOperationResult<T> Create() => new();

    public void AddSuccess(T item) => Succeeded.Add(item);

    public void AddFailure(string identifier, string reason, int? index = null) =>
        Failed.Add(new BulkOperationFailure(identifier, reason, index));

    /// <summary>
    /// Converts to a standard Result. Fails only if there are zero successes.
    /// </summary>
    public Result<BulkOperationResult<T>> ToResult()
    {
        if (IsFullFailure)
            return Result<BulkOperationResult<T>>.Failure(
                $"All {TotalAttempted} variants failed to create. See Failed list for details.",
                HttpStatusCode.BadRequest);

        return Result<BulkOperationResult<T>>.Success(this,
            IsPartialSuccess ? HttpStatusCode.MultiStatus : HttpStatusCode.Created);
    }
}