using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace BackgroundImageService.Services;

public class WallpaperService
{
    private readonly ILogger<WallpaperService> _logger;
    private readonly IConfiguration _configuration;
    private readonly WallHavenClient _wallHavenClient;

    public WallpaperService(ILogger<WallpaperService> logger, IConfiguration configuration, WallHavenClient wallHavenClient)
    {
        _logger = logger;
        _configuration = configuration;
        _wallHavenClient = wallHavenClient;
    }

    public async Task RunAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Выполняется смена обоев");
        
        try
        {
            var (bytes, extension) = await _wallHavenClient.GetImageAsync(stoppingToken);
            if (bytes == null)
            {
                throw new InvalidOperationException("Не найдены изображения");
            }
            
            _logger.LogInformation("Новые обои успешно скачаны");

            var dir = Path.GetFullPath(_configuration.GetValue("GeneratedImagesDir", "Wallpapers") ?? "Wallpapers");
            if (Directory.GetParent(dir) == null)
            {
                throw new InvalidOperationException($"GeneratedImagesDir указывает на корень диска ({dir}) — очистка папки запрещена");
            }
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir);
            }
            
            if (_configuration.GetValue("ClearOldImages", true))
            {
                var dirInfo = new DirectoryInfo(dir);
                foreach (var file in dirInfo.EnumerateFiles())
                {
                    if (file.Extension.ToLowerInvariant() is not (".jpg" or ".jpeg" or ".png"))
                    {
                        continue;
                    }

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