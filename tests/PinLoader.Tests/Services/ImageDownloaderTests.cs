using System.Net;
using PinLoader.Models;
using PinLoader.Services;

namespace PinLoader.Tests.Services;

public class ImageDownloaderTests
{
    [Fact]
    public void SelectBestImageUrl_PicksLargestWidth()
    {
        var images = new Dictionary<string, PinImage>
        {
            ["150x150"] = new PinImage("http://example.com/150.jpg", 150, 150),
            ["400x300"] = new PinImage("http://example.com/400.jpg", 400, 300),
            ["1200x"] = new PinImage("http://example.com/1200.jpg", 1200, 900)
        };

        var result = ImageDownloader.SelectBestImageUrl(images);

        Assert.Equal("http://example.com/1200.jpg", result);
    }

    [Fact]
    public void SelectBestImageUrl_NullImages_ReturnsEmpty()
    {
        var result = ImageDownloader.SelectBestImageUrl(null);

        Assert.Equal(string.Empty, result);
    }

    [Fact]
    public async Task DownloadImageAsync_CreatesFileOnDisk()
    {
        var fakeBytes = new byte[] { 0xFF, 0xD8, 0xFF };
        var handler = new MockHttpHandler(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new ByteArrayContent(fakeBytes)
        });
        var httpClient = new HttpClient(handler);
        var downloader = new ImageDownloader(httpClient);

        var tempDir = Path.Combine(Path.GetTempPath(), $"pinloader_test_{Guid.NewGuid():N}");
        try
        {
            var filePath = await downloader.DownloadImageAsync(
                "http://example.com/image.jpg", tempDir, "pin123");

            Assert.True(File.Exists(filePath));
            Assert.Equal(fakeBytes, await File.ReadAllBytesAsync(filePath));
            Assert.Equal(Path.Combine(tempDir, "pin123", "image.jpg"), filePath);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }

    private class MockHttpHandler : HttpMessageHandler
    {
        private readonly HttpResponseMessage _response;
        public MockHttpHandler(HttpResponseMessage response) => _response = response;

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
            => Task.FromResult(_response);
    }
}
