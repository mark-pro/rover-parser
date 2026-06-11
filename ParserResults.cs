namespace Rover;

internal abstract record ParseResult<T>;

internal sealed record Success<T>(T Value, int NextIndex) : ParseResult<T>;

internal sealed record Failure<T>(ParseError Error) : ParseResult<T>;

internal sealed record ParseError(string Message, int Position);

internal static class ParseResult
{
    internal static Failure<T> Fail<T>(string message, int positon) => new(new(message, positon));

    internal static Failure<T> Fail<T>(ParseError error) => new(error);

    internal static Success<T> Ok<T>(T value, int nextIndex) => new(value, nextIndex);

    internal static Failure<T> UnexpectedState<T>(int index) =>
        Fail<T>("Unexpected parse state.", index);
}
