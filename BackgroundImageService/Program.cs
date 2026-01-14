using BackgroundImageService.Services;
using Quartz;
using Serilog;

var config = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.local.json", optional: true)
    .Build();

Host.CreateDefaultBuilder(args)
    .UseWindowsService()
    .ConfigureServices((ctx, services) =>
    {
        if (config.AsEnumerable().Any())
        {
            ctx.Configuration = config;
            services.AddSingleton<IConfiguration>(config);
        }

        services.AddTransient<WallHavenClient>();
        services.AddHostedService<StartingService>();
        
        services.AddQuartz(q =>
        {
            q.AddJob<WallpaperJob>(opts => opts.WithIdentity(new JobKey(nameof(WallpaperJob))));

#if DEBUG
            q.AddTrigger(t => t
                .ForJob(nameof(WallpaperJob))
                .WithIdentity("WallpaperTrigger")
                .StartNow()
                .WithSimpleSchedule(x => x.WithRepeatCount(0))
            );
#else
            var cron = ctx.Configuration["Cron"] ?? "0 0 9 * * ?";

            q.AddTrigger(t => t
                .ForJob(nameof(WallpaperJob))
                .WithIdentity("WallpaperTrigger")
                .WithCronSchedule(cron, x => x.InTimeZone(TimeZoneInfo.Local))
            );
#endif
            
            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);
        });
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
    .Build()
    .Run();
