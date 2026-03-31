using PinLoader.Services;

namespace PinLoader.Tests.Services;

public class BoardDownloaderTests
{
    [Fact]
    public void ParseBoardUrl_StandardUrl_ReturnsOwnerAndSlug()
    {
        var (owner, slug) = BoardDownloader.ParseBoardUrl("https://ie.pinterest.com/Neferpitoo/closet/");

        Assert.Equal("Neferpitoo", owner);
        Assert.Equal("closet", slug);
    }

    [Fact]
    public void ParseBoardUrl_NoTrailingSlash_ReturnsOwnerAndSlug()
    {
        var (owner, slug) = BoardDownloader.ParseBoardUrl("https://pinterest.com/user/board");

        Assert.Equal("user", owner);
        Assert.Equal("board", slug);
    }

    [Fact]
    public void ParseBoardUrl_InvalidUrl_Throws()
    {
        Assert.Throws<ArgumentException>(() => BoardDownloader.ParseBoardUrl("https://google.com"));
    }

    [Fact]
    public void Slugify_ConvertsSpacesAndSpecialChars()
    {
        var result = BoardDownloader.Slugify("My Board (2024)");

        Assert.Equal("my-board-2024", result);
    }
}
