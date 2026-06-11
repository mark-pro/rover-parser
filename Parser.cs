namespace Rover;

using static ParseResult;

internal static class Parser
{
    internal abstract record Entry;

    internal sealed record Branch(string Name, Entry[] Entries) : Entry;

    internal sealed record Leaf(string Value) : Entry;

    public static ParseResult<Entry[]> Parse(string input, int index = 0)
    {
        index = SkipWhitespace(input, index);

        if (!HasChar(input, index, '('))
            return Fail<Entry[]>("Input must start with '('.", index);

        var entriesResult = ParseEntries(input, index);
        if (entriesResult is Failure<Entry[]> failure)
            return failure;

        if (entriesResult is not Success<Entry[]> success)
            return UnexpectedState<Entry[]>(index);

        var nextIndex = SkipWhitespace(input, success.NextIndex);

        if (nextIndex != input.Length)
            return Fail<Entry[]>("Unexpected trailing input.", nextIndex);

        return Ok(success.Value, nextIndex);
    }

    private static ParseResult<Entry[]> ParseEntries(string input, int index)
    {
        var openParen = Expect(input, index, '(');
        if (openParen is Failure<char> openParenFailure)
            return Fail<Entry[]>(openParenFailure.Error);

        if (openParen is not Success<char> openParenSuccess)
            return UnexpectedState<Entry[]>(index);

        index = openParenSuccess.NextIndex;

        var entries = new List<Entry>();

        while (true)
        {
            index = SkipWhitespace(input, index);

            if (index >= input.Length)
                return Fail<Entry[]>("Unclosed '(' in input.", index);

            if (input[index] == ')')
                return Ok<Entry[]>([.. entries], index + 1);

            var namedResult = ParseIdentifier(input, index);
            if (namedResult is Failure<string> nameFailure)
                return Fail<Entry[]>(nameFailure.Error);

            if (namedResult is not Success<string> nameSuccess)
                return UnexpectedState<Entry[]>(index);

            var name = nameSuccess.Value;
            index = SkipWhitespace(input, nameSuccess.NextIndex);

            var entryResult = ParseEntryTail(input, index, name);
            if (entryResult is Failure<Entry> entryFailure)
                return Fail<Entry[]>(entryFailure.Error);

            if (entryResult is not Success<Entry> entrySuccess)
                return UnexpectedState<Entry[]>(index);

            entries.Add(entrySuccess.Value);

            index = SkipWhitespace(input, entrySuccess.NextIndex);

            if (HasChar(input, index, ','))
            {
                index++;
                continue;
            }

            if (HasChar(input, index, ')'))
                return Ok<Entry[]>([.. entries], index + 1);

            return Fail<Entry[]>($"Unexpected character '{CurrentOrEof(input, index)}'.", index);
        }
    }

    private static ParseResult<Entry> ParseEntryTail(string input, int index, string name)
    {
        if (!HasChar(input, index, '('))
            return Ok<Entry>(new Leaf(name), index);

        var childrenResult = ParseEntries(input, index);
        if (childrenResult is Failure<Entry[]> failure)
            return Fail<Entry>(failure.Error);

        if (childrenResult is not Success<Entry[]> childrenSuccess)
            return UnexpectedState<Entry>(index);

        return Ok<Entry>(new Branch(name, childrenSuccess.Value), childrenSuccess.NextIndex);
    }

    private static ParseResult<string> ParseIdentifier(string input, int index)
    {
        index = SkipWhitespace(input, index);
        var start = index;

        while (
            index < input.Length
            && input[index] is not '(' and not ')' and not ','
            && !char.IsWhiteSpace(input[index])
        )
            index++;

        return start == index
            ? Fail<string>("Expected identifier.", index)
            : Ok(input[start..index], index);
    }

    private static ParseResult<char> Expect(string input, int index, char expected)
    {
        if (index >= input.Length)
            return Fail<char>($"Expected '{expected}' but reached end of input.", index);

        if (input[index] != expected)
            return Fail<char>($"Expected '{expected}' but found '{input[index]}'.", index);

        return Ok(expected, index + 1);
    }

    private static bool HasChar(string input, int index, char expected) =>
        index < input.Length && input[index] == expected;

    private static string CurrentOrEof(string input, int index) =>
        index < input.Length ? input[index].ToString() : "end of input";

    private static int SkipWhitespace(string input, int index)
    {
        while (index < input.Length && char.IsWhiteSpace(input[index]))
            index++;

        return index;
    }
}
