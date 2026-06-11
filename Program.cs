using Rover;
using static Rover.Formatters;

const string INPUT = "(id, name, email, type(id, name, customFields(c1, c2, c3)), externalId)";

var input = args.FirstOrDefault();

var parseResult = Parser.Parse(input ?? INPUT);

if (parseResult is Failure<Parser.Entry[]> failure)
{
    Console.WriteLine($"Parse error at position {failure.Error.Position}: {failure.Error.Message}");
}
else if (parseResult is Success<Parser.Entry[]> success)
{
    Console.WriteLine("Original order:");
    Console.WriteLine(Formatter.Format(success.Value));
    Console.WriteLine();
    Console.WriteLine("Alphabetical order:");
    Console.WriteLine(OrderedFormatter.Format(success.Value));
}
