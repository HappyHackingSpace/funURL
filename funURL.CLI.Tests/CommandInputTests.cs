using funURL.CLI.Core;

namespace funURL.CLI.Tests;

public class CommandInputTests
{
    [Fact]
    public async Task ArgumentWinsOverStandardInput()
    {
        var value = await CommandInput.FromArgumentOrReaderAsync(
            "https://arg.example",
            new StringReader("https://stdin.example\n"),
            TestContext.Current.CancellationToken
        );

        Assert.Equal("https://arg.example", value);
    }

    [Fact]
    public async Task ReadsTheFirstLineWhenTheArgumentIsOmitted()
    {
        var value = await CommandInput.FromArgumentOrReaderAsync(
            null,
            new StringReader("  https://stdin.example  \nhttps://second.example\n"),
            TestContext.Current.CancellationToken
        );

        Assert.Equal("https://stdin.example", value);
    }

    [Fact]
    public async Task ReturnsEmptyWhenNeitherSourceHasAValue()
    {
        var value = await CommandInput.FromArgumentOrReaderAsync(null, new StringReader(""), TestContext.Current.CancellationToken);

        Assert.Equal(string.Empty, value);
    }
}
