using PinLoader.Configuration;
using PinLoader.Services;

namespace PinLoader.Tests.Services;

public class PinterestAuthServiceTests
{
    [Fact]
    public async Task SaveAndLoadToken_RoundTrips()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var tokenPath = Path.Combine(dir, "token.json");

        try
        {
            var service = new PinterestAuthService();
            var original = new TokenData
            {
                AccessToken = "test-access-token",
                RefreshToken = "test-refresh-token",
                ExpiresAt = new DateTime(2099, 6, 15, 12, 0, 0, DateTimeKind.Utc)
            };

            await service.SaveTokenAsync(original, tokenPath);
            var loaded = await service.LoadTokenAsync(tokenPath);

            Assert.NotNull(loaded);
            Assert.Equal(original.AccessToken, loaded.AccessToken);
            Assert.Equal(original.RefreshToken, loaded.RefreshToken);
            Assert.Equal(original.ExpiresAt, loaded.ExpiresAt);
        }
        finally
        {
            if (Directory.Exists(dir))
                Directory.Delete(dir, recursive: true);
        }
    }

    [Fact]
    public async Task LoadToken_MissingFile_ReturnsNull()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var tokenPath = Path.Combine(dir, "nonexistent.json");

        var service = new PinterestAuthService();
        var result = await service.LoadTokenAsync(tokenPath);

        Assert.Null(result);
    }

    [Fact]
    public async Task GetAccessToken_ValidStoredToken_DoesNotReauth()
    {
        var dir = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString());
        var tokenPath = Path.Combine(dir, "token.json");

        try
        {
            var service = new PinterestAuthService();
            var saved = new TokenData
            {
                AccessToken = "valid-access-token",
                RefreshToken = "valid-refresh-token",
                ExpiresAt = DateTime.UtcNow.AddHours(1)
            };

            await service.SaveTokenAsync(saved, tokenPath);

            var config = new PinLoaderConfig
            {
                TokenFilePath = tokenPath
            };

            // If the token is valid, GetAccessTokenAsync returns it directly
            // without triggering RunOAuthFlowAsync (which would throw).
            var accessToken = await service.GetAccessTokenAsync(config);

            Assert.Equal(saved.AccessToken, accessToken);
        }
        finally
        {
            if (Directory.Exists(dir))
                Directory.Delete(dir, recursive: true);
        }
    }
}
