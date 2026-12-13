using System.Text;
using DevFlow.Application.Common.Exceptions;
using DevFlow.Infrastructure.Storage;
using Microsoft.Extensions.Options;

namespace DevFlow.UnitTests.Infrastructure;

public sealed class LocalFileStorageServiceTests : IDisposable
{
    private readonly string _root = Path.Combine(Path.GetTempPath(), "devflow-storage-tests", Guid.NewGuid().ToString("N"));
    private readonly LocalFileStorageService _storage;

    public LocalFileStorageServiceTests()
    {
        _storage = new LocalFileStorageService(Options.Create(new FileStorageSettings { LocalPath = _root }));
    }

    [Fact]
    public async Task Upload_ThenOpenRead_ReturnsSameBytes_AndKeyEndsWithExtension()
    {
        var payload = Encoding.UTF8.GetBytes("hello attachments");
        var key = await _storage.UploadAsync(new MemoryStream(payload), ".PDF", "application/pdf", CancellationToken.None);

        Assert.EndsWith(".pdf", key);
        await using var read = await _storage.OpenReadAsync(key, CancellationToken.None);
        using var buffer = new MemoryStream();
        await read.CopyToAsync(buffer);
        Assert.Equal(payload, buffer.ToArray());
    }

    [Fact]
    public async Task OpenRead_MissingKey_ThrowsNotFound()
        => await Assert.ThrowsAsync<NotFoundException>(() => _storage.OpenReadAsync("2026/01/missing.pdf", CancellationToken.None));

    [Fact]
    public async Task Delete_RemovesObject_AndIsIdempotent()
    {
        var key = await _storage.UploadAsync(new MemoryStream(new byte[] { 1, 2, 3 }), ".txt", "text/plain", CancellationToken.None);
        await _storage.DeleteAsync(key, CancellationToken.None);
        await _storage.DeleteAsync(key, CancellationToken.None); // second delete must not throw

        await Assert.ThrowsAsync<NotFoundException>(() => _storage.OpenReadAsync(key, CancellationToken.None));
    }

    [Fact]
    public async Task OpenRead_PathTraversalKey_IsRejected()
        => await Assert.ThrowsAnyAsync<Exception>(() => _storage.OpenReadAsync("../outside.txt", CancellationToken.None));

    public void Dispose()
    {
        try { Directory.Delete(_root, recursive: true); }
        catch { /* best effort test cleanup */ }
    }
}
