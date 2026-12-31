using System;
using System.IO;
using System.Linq;
using System.Threading;
using BackgroundImageService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Win32;
using Serilog;

if (args.Length > 0)
{
    switch (args[0].ToLowerInvariant())
    {
        case "install-menu":
            InstallContextMenu(Environment.ProcessPath);
            return 0;

        case "uninstall-menu":
            UninstallContextMenu();
            return 0;
    }
}

var host = Host.CreateDefaultBuilder(args)
    .UseContentRoot(AppContext.BaseDirectory)
    .ConfigureAppConfiguration((_, builder) =>
    {
        // локальные настройки перекрывают appsettings.json, переменные окружения и аргументы
        builder.SetBasePath(AppContext.BaseDirectory);
        builder.AddJsonFile("appsettings.local.json", optional: true, reloadOnChange: false);
    })
    .ConfigureServices((ctx, services) =>
    {
        services.AddHttpClient<WallHavenClient>();
        services.AddTransient<WallpaperService>();
    })
    .UseSerilog((ctx, cfg) =>
    {
        var filePath = ctx.Configuration["Logging:File:Path"] ?? "logs\\log-.txt";
        if (!Path.IsPathRooted(filePath))
        {
            // относительный путь считаем от папки exe, а не от CWD (из контекстного меню CWD — system32)
            filePath = Path.Combine(AppContext.BaseDirectory, filePath);
        }
        var rolling = Enum.TryParse<RollingInterval>(ctx.Configuration["Logging:File:RollingInterval"], out var r)
            ? r
            : RollingInterval.Day;
        var retain = int.TryParse(ctx.Configuration["Logging:File:RetainedFileCountLimit"], out var rc)
            ? rc
            : 14;

        Directory.CreateDirectory(Path.GetDirectoryName(filePath)!);

        cfg.MinimumLevel.Information()
            .Enrich.FromLogContext()
            .WriteTo.File(
                filePath,
                rollingInterval: rolling,
                retainedFileCountLimit: retain,
                shared: true,
                flushToDiskInterval: TimeSpan.FromSeconds(2))
            .WriteTo.Console();
    })
    .Build();

try
{
    var service = host.Services.GetRequiredService<WallpaperService>();
    await service.RunAsync(CancellationToken.None);

    Environment.ExitCode = 0;
    return 0;
}
catch (Exception ex)
{
    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogCritical(ex, "Приложение завершено с ошибкой");

    Environment.ExitCode = 1;
    return 1;
}


#pragma warning disable CA1416

static void InstallContextMenu(string exePath)
{
    using var classes = Registry.CurrentUser.OpenSubKey(@"Software\Classes", true);

    if (classes == null)
        throw new InvalidOperationException("Не удалось открыть реестр");

    var shellPath = @"DesktopBackground\shell\ChangeWallpaper";
    var commandPath = $@"{shellPath}\command";

    using (var shell = classes.CreateSubKey(shellPath))
    {
        shell!.SetValue(null, "Следующее фоновое изображение");
        shell.SetValue("Icon", $"\"{exePath}\",0");
    }

    using (var command = classes.CreateSubKey(commandPath))
    {
        command!.SetValue(null, $"\"{exePath}\" change");
    }
}

static void UninstallContextMenu()
{
    using var classes = Registry.CurrentUser.OpenSubKey(@"Software\Classes", true);
    classes?.DeleteSubKeyTree(@"DesktopBackground\shell\ChangeWallpaper", false);
}

#pragma warning restore CA1416
