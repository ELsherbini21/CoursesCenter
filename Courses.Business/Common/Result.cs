namespace Courses.Business.Common;

/// <summary>What a service tells the controller: did it work, and what message to show.</summary>
public record Result(bool Success, string Message)
{
    public static Result Ok(string message = "") => new(true, message);
    public static Result Fail(string message) => new(false, message);
}

/// <summary>A <see cref="Result"/> that also carries a value when it works.</summary>
public record Result<T>(bool Success, string Message, T? Value) : Result(Success, Message)
{
    public static Result<T> Ok(T value, string message = "") => new(true, message, value);
    public static new Result<T> Fail(string message) => new(false, message, default);
}
