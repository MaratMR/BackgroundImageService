using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using BackgroundImageService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BackgroundImageService.Tests;

public class WallhavenClientHttpTests
{
    private const string SearchUrl = "https://wallhaven.cc/api/v1/search";
    private const string ImageUrl = "https://wallhaven.cc/images/test/ab/cdef.jpg";

    private sealed class StubHandler : HttpMessageHandler
    {
        public List<HttpRequestMessage> Requests { get; } = new();

        public string SearchJson { get; set; } =
            $$"""{"data":[{"path":"{{ImageUrl}}","file_type":"image/jpeg"}]}""";

        public byte[] ImageBytes { get; set; } = [1, 2, 3, 4];

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Requests.Add(request);

            HttpResponseMessage response;
            if (request.RequestUri.AbsoluteUri.StartsWith(SearchUrl))
            {
                response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = new StringContent(SearchJson, Encoding.UTF8, "application/json"),
                };
            }
            else
            {
                var content = new ByteArrayContent(ImageBytes);
                content.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("image/jpeg");
                response = new HttpResponseMessage(HttpStatusCode.OK) { Content = content };
            }

            return Task.FromResult(response);
        }
    }

    private static (WallHavenClient Client, StubHandler Handler) CreateClient(Dictionary<string, string> settings = null)
    {
        settings ??= new Dictionary<string, string>();
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        var handler = new StubHandler();
        return (new WallHavenClient(new HttpClient(handler), config, NullLogger<WallHavenClient>.Instance), handler);
    }

    [Fact]
    public async Task GetImageAsync_ReturnsBytesAndExtension()
    {
        var (client, handler) = CreateClient();

        var (bytes, extension) = await client.GetImageAsync();

        Assert.Equal(handler.ImageBytes, bytes);
        Assert.Equal("jpg", extension);
        Assert.Equal(2, handler.Requests.Count);
    }

    [Fact]
    public async Task GetImageAsync_SendsApiKeyAsHeader_NotInQuery()
    {
        var (client, handler) = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:ApiKey"] = "secret-key",
        });

        await client.GetImageAsync();

        var search = handler.Requests.First();
        Assert.True(search.Headers.Contains("X-Api-Key"));
        Assert.Equal("secret-key", string.Join("", search.Headers.GetValues("X-Api-Key")));
        Assert.True(
            search.RequestUri.Query.IndexOf("apikey", StringComparison.OrdinalIgnoreCase) < 0,
            $"apikey не должен попадать в query: {search.RequestUri.Query}");
    }

    [Fact]
    public async Task GetImageAsync_WithoutApiKey_SendsNoHeader()
    {
        var (client, handler) = CreateClient();

        await client.GetImageAsync();

        Assert.False(handler.Requests.First().Headers.Contains("X-Api-Key"));
    }

    [Fact]
    public async Task GetImageAsync_EmptyResultSet_ReturnsNulls()
    {
        var (client, handler) = CreateClient();
        handler.SearchJson = """{"data":[]}""";

        var (bytes, extension) = await client.GetImageAsync();

        Assert.Null(bytes);
        Assert.Null(extension);
        Assert.Single(handler.Requests); // до скачивание картинки дело не дошло
    }

    [Fact]
    public async Task GetImageAsync_MalformedResponse_ReturnsNullsInsteadOfCrash()
    {
        var (client, handler) = CreateClient();
        handler.SearchJson = """{"meta":{"current_page":1}}""";

        var (bytes, extension) = await client.GetImageAsync();

        Assert.Null(bytes);
    }

    [Fact]
    public async Task GetImageAsync_UrlWithoutExtension_FallsBackToFileType()
    {
        var (client, handler) = CreateClient();
        handler.SearchJson = """{"data":[{"path":"https://wallhaven.cc/images/test/abcdef","file_type":"image/png"}]}""";

        var (bytes, extension) = await client.GetImageAsync();

        Assert.Equal("png", extension);
    }
}
