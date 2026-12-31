using BackgroundImageService.Utils;
using Xunit;

namespace BackgroundImageService.Tests;

public class RandomStringGeneratorTests
{
    [Theory]
    [InlineData(1)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(10)]
    [InlineData(64)]
    public void GetRandomString_ReturnsRequestedLength(int length)
    {
        var result = RandomStringGenerator.GetRandomString(length);
        Assert.Equal(length, result.Length);
    }

    [Fact]
    public void GetRandomString_UsesOnlyLatinLettersAndDigits()
    {
        var result = RandomStringGenerator.GetRandomString(200);
        Assert.All(result, c => Assert.True(char.IsAsciiLetterOrDigit(c), $"Символ '{c}' вне допустимого набора"));
    }
}
