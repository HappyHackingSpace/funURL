using System.CommandLine;
using funURL.CLI.Core;
using funURL.CLI.Functional;

namespace funURL.CLI.Commands;

/// <summary>
/// Command to URL-decode strings.
/// </summary>
public class DecodeCommand : Command
{
    private readonly Argument<string?> inputArgument = new("input")
    {
        Description = "String to decode (read from standard input when omitted)",
        Arity = ArgumentArity.ZeroOrOne,
    };
    private readonly Option<bool> queryOption = new("--query", "-c") { Description = "Decode as query component (handles + as spaces)" };

    private DecodeCommand()
        : base("decode", "URL-decode a string")
    {
        Arguments.Add(inputArgument);
        Options.Add(queryOption);

        SetAction(
            async (parseResult, cancellationToken) =>
            {
                var input = await CommandInput.FromArgumentOrReaderAsync(parseResult.GetValue(inputArgument), Console.In, cancellationToken);
                var asQuery = parseResult.GetValue(queryOption);

                var result = UrlOperations.ValidateInput(input, "Input").Map(validInput => UrlOperations.Decode(validInput, asQuery));

                await result.Match(
                    Succ: async value => await Console.Out.WriteLineAsync(value.AsMemory(), cancellationToken),
                    Fail: async error => await Console.Error.WriteLineAsync(error.Message.AsMemory(), cancellationToken)
                );
            }
        );
    }

    public static DecodeCommand Create() => new();
}
