namespace Rover;

internal static class Formatters
{
    internal static readonly IFormatter OrderedFormatter = new DefaultFormatter(entry =>
        entry switch
        {
            Parser.Leaf leaf => leaf.Value,
            Parser.Branch branch => branch.Name,
            _ => string.Empty,
        }
    );

    internal static readonly IFormatter Formatter = new DefaultFormatter();

    private sealed class DefaultFormatter(Func<Parser.Entry, string>? selector = null) : IFormatter
    {
        private readonly Func<Parser.Entry, string>? _selector = selector;

        public string Format(IEnumerable<Parser.Entry> entries) =>
            string.Join(Environment.NewLine, FormatEntries(entries, 0));

        private IEnumerable<string> FormatEntries(IEnumerable<Parser.Entry> entries, int depth)
        {
            var orderedEntries = _selector is null
                ? entries
                : entries.OrderBy(_selector, StringComparer.OrdinalIgnoreCase);

            var line = $"{new string(' ', depth * 2)}- ";

            foreach (var entry in orderedEntries)
            {
                switch (entry)
                {
                    case Parser.Leaf leaf:
                        yield return line + leaf.Value;
                        break;
                    case Parser.Branch branch:
                        yield return line + branch.Name;
                        foreach (var child in FormatEntries(branch.Entries, depth + 1))
                            yield return child;
                        break;
                }
            }
        }
    }
}

internal interface IFormatter
{
    string Format(IEnumerable<Parser.Entry> entries);
}
