using DndMcpAICsharpFun.Features.Retrieval;

namespace DndMcpAICsharpFun.Tests.Retrieval;

internal sealed class ThrowingMessageHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
        => throw new HttpRequestException("simulated network failure");
}

public sealed class ModelDownloaderTests : IDisposable
{
    private readonly string _tempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());

    public void Dispose()
    {
        if (Directory.Exists(_tempDir))
            Directory.Delete(_tempDir, recursive: true);
    }

    private RerankerOptions MakeOpts(string modelUrl = "http://localhost:19999/model.onnx",
        string vocabUrl = "http://localhost:19999/vocab.txt") =>
        new()
        {
            Enabled = true,
            ModelPath = _tempDir,
            ModelUrl = modelUrl,
            VocabUrl = vocabUrl
        };

    [Fact]
    public async Task EnsureModelAsync_WhenBothFilesExist_ReturnsTrueWithoutDownload()
    {
        Directory.CreateDirectory(_tempDir);
        await File.WriteAllTextAsync(Path.Combine(_tempDir, "model.onnx"), "stub", TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(_tempDir, "vocab.txt"), "stub", TestContext.Current.CancellationToken);

        using var client = new HttpClient(new ThrowingMessageHandler());
        var result = await ModelDownloader.EnsureModelAsync(
            MakeOpts(), client, NullLogger.Instance, CancellationToken.None);

        Assert.True(result);
    }

    [Fact]
    public async Task EnsureModelAsync_WhenDownloadFails_ReturnsFalseWithoutThrowing()
    {
        using var client = new HttpClient(new ThrowingMessageHandler());
        var result = await ModelDownloader.EnsureModelAsync(
            MakeOpts(), client, NullLogger.Instance, CancellationToken.None);

        Assert.False(result);
    }

    [Fact]
    public async Task EnsureModelAsync_WhenDownloadBreaksHalfway_LeavesNoFileBehind()
    {
        using var client = new HttpClient(new BrokenBodyHandler());

        var result = await ModelDownloader.EnsureModelAsync(
            MakeOpts(), client, NullLogger.Instance, CancellationToken.None);

        Assert.False(result);
        Assert.Empty(Directory.GetFiles(_tempDir));
    }

    private sealed class BrokenBodyHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken ct)
            => Task.FromResult(new HttpResponseMessage(System.Net.HttpStatusCode.OK)
            {
                Content = new StreamContent(new BrokenStream()),
            });
    }

    // Gives one chunk, then drops like a lost connection.
    private sealed class BrokenStream : MemoryStream
    {
        private bool _sent;

        public override ValueTask<int> ReadAsync(Memory<byte> buffer, CancellationToken cancellationToken = default)
        {
            if (_sent) return ValueTask.FromException<int>(new IOException("connection lost"));
            _sent = true;
            buffer.Span[0] = 1;
            return ValueTask.FromResult(1);
        }
    }
}