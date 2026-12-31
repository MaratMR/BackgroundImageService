using System.Collections.Generic;
using BackgroundImageService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BackgroundImageService.Tests;

public class WallhavenClientQueryTests
{
    private static WallHavenClient CreateClient(Dictionary<string, string> settings)
    {
        var config = new ConfigurationBuilder().AddInMemoryCollection(settings).Build();
        return new WallHavenClient(new HttpClient(), config, NullLogger<WallHavenClient>.Instance);
    }

    [Fact]
    public void GetQueryParameters_MapsSimpleSettingsToApiNames()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:Tag"] = "nature",
            ["WallHaven:Sorting"] = "top",
            ["WallHaven:Order"] = "asc",
            ["WallHaven:TopRange"] = "1M",
            ["WallHaven:Resolution"] = "2560x1440",
            ["WallHaven:Ratio"] = "16x9",
        });

        var result = client.GetQueryParameters();

        Assert.Equal("nature", result["q"]);
        Assert.Equal("top", result["sorting"]);
        Assert.Equal("asc", result["order"]);
        Assert.Equal("1M", result["topRange"]);
        Assert.Equal("2560x1440", result["resolutions"]);
        Assert.Equal("16x9", result["ratios"]);
    }

    [Fact]
    public void GetQueryParameters_EncodesCategoriesAndPurityAsFlagStrings()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:Categories:general"] = "true",
            ["WallHaven:Categories:anime"] = "false",
            ["WallHaven:Categories:people"] = "true",
            ["WallHaven:Purity:sfw"] = "true",
            ["WallHaven:Purity:sketchy"] = "true",
            ["WallHaven:Purity:nsfw"] = "false",
        });

        var result = client.GetQueryParameters();

        Assert.Equal("101", result["categories"]);
        Assert.Equal("110", result["purity"]);
    }

    [Fact]
    public void GetQueryParameters_EmptyValuesAreOmitted()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:Tag"] = "",
            ["WallHaven:Resolution"] = "",
            ["WallHaven:Ratio"] = "16x9",
        });

        var result = client.GetQueryParameters();

        Assert.False(result.ContainsKey("q"));
        Assert.False(result.ContainsKey("resolutions"));
        Assert.Equal("16x9", result["ratios"]);
    }

    [Fact]
    public void GetQueryParameters_ApiKeyNeverAppearsInQuery()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:ApiKey"] = "secret-key",
        });

        var result = client.GetQueryParameters();

        Assert.DoesNotContain("apikey", result.Keys, System.StringComparer.OrdinalIgnoreCase);
    }

    [Fact]
    public void GetQueryParameters_RandomizeSeedAddsSixCharSeed()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:RandomizeSeed"] = "true",
        });

        var result = client.GetQueryParameters();

        Assert.True(result.ContainsKey("seed"));
        Assert.Equal(6, result["seed"].Length);
    }

    [Fact]
    public void GetQueryParameters_RandomizeSeedDisabledAddsNothing()
    {
        var client = CreateClient(new Dictionary<string, string>
        {
            ["WallHaven:RandomizeSeed"] = "false",
        });

        var result = client.GetQueryParameters();

        Assert.False(result.ContainsKey("seed"));
    }
}
