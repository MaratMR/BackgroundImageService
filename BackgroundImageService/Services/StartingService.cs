using Quartz;
using Quartz.Impl.Matchers;

namespace BackgroundImageService.Services;

public class StartingService : BackgroundService
{
    private readonly ISchedulerFactory _schedulerFactory;
    private readonly ILogger<StartingService> _logger;

    public StartingService(ISchedulerFactory schedulerFactory, ILogger<StartingService> logger)
    {
        _schedulerFactory = schedulerFactory;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var scheduler = await _schedulerFactory.GetScheduler(stoppingToken);
        var jobKeys = await scheduler.GetJobKeys(GroupMatcher<JobKey>.AnyGroup(), stoppingToken);

        foreach (var jobKey in jobKeys)
        {
            var triggers = await scheduler.GetTriggersOfJob(jobKey, stoppingToken);
            foreach (var tr in triggers)
            {
                _logger.LogInformation("{Trig} следующий вызов в {Next}", tr.Key, tr.GetNextFireTimeUtc()?.LocalDateTime);
            }
        }

    }
}