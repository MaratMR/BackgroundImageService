using Quartz;

namespace BackgroundImageService.Services;

public class WallpaperJob : IJob
{
    private readonly ILogger<WallpaperJob> _logger;
    private readonly IConfiguration _configuration;
    private readonly WallHavenClient _wallHavenClient;

    public WallpaperJob(ILogger<WallpaperJob> logger, IConfiguration configuration, WallHavenClient wallHavenClient)
    {
        _logger = logger;
        _configuration = configuration;
        _wallHavenClient = wallHavenClient;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Запущена джоба для смены обоев");
        var stoppingToken = context.CancellationToken;
        
        try
        {
            var (bytes, extension) = await _wallHavenClient.GetImageAsync(stoppingToken);
            if (bytes == null)
            {
                throw new Exception("Не найдены изображения");
            }
            
            _logger.LogInformation("Новые обои успешно сгенерированы");

            var dir = _configuration.GetValue("GeneratedImagesDir", "Wallpapers");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir!);
            }
            
            if (_configuration.GetValue("ClearOldImages", true))
            {
                var dirInfo = new DirectoryInfo(dir);
                foreach (var file in dirInfo.EnumerateFiles())
                {
                    File.Delete(file.FullName);
                    _logger.LogDebug("Изображение удалено: {Path}", file.FullName);
                }
            }

            var path = Path.Combine(dir, $"{DateTime.Now.Ticks}.{extension}");
            await File.WriteAllBytesAsync(path, bytes, stoppingToken);
            
            _logger.LogInformation("Новые обои сохранены");

            WallpaperChanger.Set(path);
            _logger.LogInformation("Обои обновлены: {Path}", Path.GetFullPath(path));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Произошла ошибка при обновлении обоев");
        }
    }
}