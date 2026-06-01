using Application.Exceptions;

namespace Shared.Domain.Utilities; 
public static class ChecksUtility
{
    public static void IsNull<T>(T entity)
    {
        if (entity == null)
            throw new ArgumentNullException($" {typeof(T)} is Null");
    }

    public static void IsNullOrEmpty(string str, string msg)
    {
        if (string.IsNullOrEmpty(str))
            throw new ArgumentException($"{msg} cannot by null or empty.");
    }

    public static void DoesExist<T>(T entity, string Model = "Model")
    {
        if (entity is null)
            throw new NotFoundException($"{Model} doesn't exist.");
    }
}
