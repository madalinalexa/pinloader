using System.Net;
using PinLoader.Models;
using PinLoader.Services;

namespace PinLoader.Tests.Services;

public class PinterestApiClientTests
{
    private class MockHttpHandler : HttpMessageHandler
    {
        private readonly Queue<HttpResponseMessage> _responses = new();
        public void Enqueue(HttpResponseMessage response) => _responses.Enqueue(response);

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken ct)
            => Task.FromResult(_responses.Dequeue());
    }

    private static HttpClient CreateClient(MockHttpHandler handler)
    {
        return new HttpClient(handler)
        {
            BaseAddress = new Uri("https://api.pinterest.com/v5/")
        };
    }

    [Fact]
    public async Task GetBoardAsync_ReturnsBoardModel()
    {
        var handler = new MockHttpHandler();
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"id":"123","name":"Test Board","description":"A board","url":"/test/board/","pin_count":5,"created_at":"2024-01-01"}""",
                System.Text.Encoding.UTF8,
                "application/json")
        });

        using var httpClient = CreateClient(handler);
        var client = new PinterestApiClient(httpClient);

        var board = await client.GetBoardAsync("test/board");

        Assert.Equal("123", board.Id);
        Assert.Equal("Test Board", board.Name);
        Assert.Equal("A board", board.Description);
        Assert.Equal("/test/board/", board.Url);
        Assert.Equal(5, board.PinCount);
        Assert.Equal("2024-01-01", board.CreatedAt);
    }

    [Fact]
    public async Task GetBoardPinsAsync_PaginatesTwoPages()
    {
        var handler = new MockHttpHandler();
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"items":[{"id":"pin1","title":"Pin 1"}],"bookmark":"page2"}""",
                System.Text.Encoding.UTF8,
                "application/json")
        });
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"items":[{"id":"pin2","title":"Pin 2"}],"bookmark":null}""",
                System.Text.Encoding.UTF8,
                "application/json")
        });

        using var httpClient = CreateClient(handler);
        var client = new PinterestApiClient(httpClient);

        var pins = new List<Pin>();
        await foreach (var pin in client.GetBoardPinsAsync("test/board"))
        {
            pins.Add(pin);
        }

        Assert.Equal(2, pins.Count);
        Assert.Equal("pin1", pins[0].Id);
        Assert.Equal("Pin 1", pins[0].Title);
        Assert.Equal("pin2", pins[1].Id);
        Assert.Equal("Pin 2", pins[1].Title);
    }

    [Fact]
    public async Task GetSectionsAsync_ReturnsAllSections()
    {
        var handler = new MockHttpHandler();
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(
                """{"items":[{"id":"s1","title":"Section 1","pin_count":3},{"id":"s2","title":"Section 2","pin_count":5}],"bookmark":null}""",
                System.Text.Encoding.UTF8,
                "application/json")
        });

        using var httpClient = CreateClient(handler);
        var client = new PinterestApiClient(httpClient);

        var sections = await client.GetSectionsAsync("test/board");

        Assert.Equal(2, sections.Count);
        Assert.Equal("s1", sections[0].Id);
        Assert.Equal("Section 1", sections[0].Title);
        Assert.Equal(3, sections[0].PinCount);
        Assert.Equal("s2", sections[1].Id);
        Assert.Equal("Section 2", sections[1].Title);
        Assert.Equal(5, sections[1].PinCount);
    }

    [Fact]
    public async Task GetBoardPinsAsync_Non200_ThrowsHttpRequestException()
    {
        var handler = new MockHttpHandler();
        handler.Enqueue(new HttpResponseMessage(HttpStatusCode.Unauthorized)
        {
            Content = new StringContent("Unauthorized")
        });

        using var httpClient = CreateClient(handler);
        var client = new PinterestApiClient(httpClient);

        await Assert.ThrowsAsync<HttpRequestException>(async () =>
        {
            await foreach (var _ in client.GetBoardPinsAsync("test/board"))
            {
            }
        });
    }
}
