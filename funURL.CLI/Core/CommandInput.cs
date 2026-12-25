namespace funURL.CLI.Core;

/// <summary>
/// Resolves the value a single-input command works on.
/// </summary>
public static class CommandInput
{
    /// <summary>
    /// Returns the argument, or the first line of standard input when it is omitted, so a URL can be piped in or typed.
    /// </summary>
    /// <param name="argument">The value given on the command line, if any</param>
    /// <param name="input">The reader to fall back to</param>
    /// <param name="cancellationToken">Cancels the read</param>
    /// <returns>The value, or an empty string when neither source has one</returns>
    public static async Task<string> FromArgumentOrReaderAsync(string? argument, TextReader input, CancellationToken cancellationToken)
    {
        if (argument is not null)
        {
            return argument;
        }

        // Console.In reads synchronously and ignores the token, so the read runs on another
        // thread: Ctrl+C then ends the command while the read still waits for a line.
        var line = await Task.Run(input.ReadLine, CancellationToken.None).WaitAsync(cancellationToken);
        return line ?? string.Empty;
    }
}
