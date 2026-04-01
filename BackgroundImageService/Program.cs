using System;
using System.IO;
using System.Linq;
using System.Threading;
using BackgroundImageService.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.local.json", optional: true)
    .Build();

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((ctx, services) =>
    {
        if (config.AsEnumerable().Any())
        {
            ctx.Configuration = config;
            services.AddSingleton<IConfiguration>(config);
        }

        services.AddTransient<WallHavenClient>();
        services.AddTransient<WallpaperService>();
    })
    .UseSerilog((ctx, cfg) =>
    {
        var filePath = ctx.Configuration["Logging:File:Path"] ?? "logs\\log-.txt";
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
}
catch (Exception ex)
{
    var logger = host.Services.GetRequiredService<ILogger<Program>>();
    logger.LogCritical(ex, "Приложение завершено с ошибкой");
    Environment.ExitCode = 1;
}

