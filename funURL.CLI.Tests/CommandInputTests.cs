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
    public async Task ReadsTheFirstLineAsIsWhenTheArgumentIsOmitted()
    {
        var value = await CommandInput.FromArgumentOrReaderAsync(
            null,
            new StringReader(" hello world \nhttps://second.example\n"),
            TestContext.Current.CancellationToken
        );

        Assert.Equal(" hello world ", value);
    }

    [Fact]
    public async Task ReturnsEmptyWhenNeitherSourceHasAValue()
    {
        var value = await CommandInput.FromArgumentOrReaderAsync(null, new StringReader(""), TestContext.Current.CancellationToken);

        Assert.Equal(string.Empty, value);
    }

    [Fact(Timeout = 5000)]
    public async Task CancellationEndsAReadThatStillWaits()
    {
        using var blocked = new BlockingReader();
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(TestContext.Current.CancellationToken);
        cancellation.CancelAfter(TimeSpan.FromMilliseconds(200));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            CommandInput.FromArgumentOrReaderAsync(null, blocked, cancellation.Token)
        );
    }

    private sealed class BlockingReader : TextReader
    {
        private readonly ManualResetEventSlim _release = new();

        public override string? ReadLine()
        {
            _release.Wait();
            return null;
        }

        // Releases the waiting read; the event is left to the finalizer because that read may still be returning.
        protected override void Dispose(bool disposing)
        {
            _release.Set();
            base.Dispose(disposing);
        }
    }
}
