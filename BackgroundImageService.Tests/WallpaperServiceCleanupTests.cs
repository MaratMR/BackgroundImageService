using System;
using System.IO;
using System.Linq;
using BackgroundImageService.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Xunit;

namespace BackgroundImageService.Tests;

public class WallpaperServiceCleanupTests : IDisposable
{
    private readonly string _dir;

    public WallpaperServiceCleanupTests()
    {
        _dir = Path.Combine(Path.GetTempPath(), "bis-tests-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(_dir);
    }

    public void Dispose()
    {
        try { Directory.Delete(_dir, true); } catch (IOException) { }
    }

    private static WallpaperService CreateService() =>
        new(NullLogger<WallpaperService>.Instance, null, null);

    [Theory]
    [InlineData("a.jpg")]
    [InlineData("b.jpeg")]
    [InlineData("c.png")]
    [InlineData("D.JPG")]
    [InlineData("old.PnG")]
    public void CleanOldWallpapers_DeletesImageFiles(string fileName)
    {
        File.WriteAllText(Path.Combine(_dir, fileName), "x");

        CreateService().CleanOldWallpapers(new DirectoryInfo(_dir));

        Assert.Empty(Directory.GetFiles(_dir));
    }

    [Theory]
    [InlineData("notes.txt")]
    [InlineData("report.pdf")]
    [InlineData("shortcut.url")]
    [InlineData("archive.jpg.zip")]
    public void CleanOldWallpapers_KeepsNonImageFiles(string fileName)
    {
        File.WriteAllText(Path.Combine(_dir, fileName), "x");

        CreateService().CleanOldWallpapers(new DirectoryInfo(_dir));

        Assert.Single(Directory.GetFiles(_dir));
    }

    [Fact]
    public void CleanOldWallpapers_MixedFolder_KeepsOnlyNonImages()
    {
        File.WriteAllText(Path.Combine(_dir, "one.jpg"), "1");
        File.WriteAllText(Path.Combine(_dir, "two.png"), "2");
        File.WriteAllText(Path.Combine(_dir, "keep.txt"), "3");

        CreateService().CleanOldWallpapers(new DirectoryInfo(_dir));

        Assert.Equal(new[] { "keep.txt" }, Directory.GetFiles(_dir).Select(Path.GetFileName));
    }

    [Fact]
    public void IsDriveRootPath_TrueForDriveRoot()
    {
        var root = Path.GetPathRoot(Path.GetTempPath()); // например "E:\"
        Assert.True(WallpaperService.IsDriveRootPath(root));
    }

    [Fact]
    public void IsDriveRootPath_FalseForNestedFolder()
    {
        Assert.False(WallpaperService.IsDriveRootPath(_dir));
    }
}
