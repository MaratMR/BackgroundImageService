using BackgroundImageService.Services;
using Quartz;

Host.CreateDefaultBuilder(args)
    .UseWindowsService()
    .ConfigureServices((ctx, services) =>
    {
        services.AddHostedService<StartingService>();
        
        services.AddQuartz(q =>
        {
            var cron = ctx.Configuration["Cron"] ?? "0 0 9 * * ?";
            q.AddJob<WallpaperJob>(opts => opts.WithIdentity(new JobKey(nameof(WallpaperJob))));
            q.AddTrigger(t => t
                .ForJob(nameof(WallpaperJob))
                .WithIdentity("WallpaperTrigger")
                .WithCronSchedule(cron, x => x.InTimeZone(TimeZoneInfo.Local))
            );
            
            services.AddQuartzHostedService(opt => opt.WaitForJobsToComplete = true);
        });
    })
    .Build()
    .Run();
