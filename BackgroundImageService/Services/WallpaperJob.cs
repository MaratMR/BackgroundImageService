using Quartz;

namespace BackgroundImageService.Services;

public class WallpaperJob : IJob
{
    private readonly ILogger<WallpaperJob> _logger;
    private readonly IConfiguration _configuration;

    public WallpaperJob(ILogger<WallpaperJob> logger, IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
    }

    public async Task Execute(IJobExecutionContext context)
    {
        _logger.LogInformation("Запущена джоба для смены обоев");
        var stoppingToken = context.CancellationToken;
        
        try
        {
            var random = new Random(Guid.NewGuid().GetHashCode());

            var configPrompts = _configuration.GetSection("Prompts").Get<string[]>();
            var prompt = configPrompts[random.Next(0, configPrompts.Length)];

            var modelId = _configuration.GetValue("Model", "black-forest-labs/FLUX.1-schnell");
            var token = _configuration.GetValue<string>("ApiToken");

            var screenWidth = _configuration.GetValue("ScreenWidth", 1920);
            var screenHeight = _configuration.GetValue("ScreenHeight", 1080);

            var bytes = await HuggingFaceClient.GenerateAsync(token, modelId, prompt, 
                screenWidth, screenHeight, random.NextInt64(), 
                NextDouble(random, 3, 6), random.Next(20, 36), stoppingToken);
            
            _logger.LogInformation("Новые обои успешно сгенерированы");

            var dir = _configuration.GetValue("GeneratedImagesDir", "Wallpapers");
            if (!Directory.Exists(dir))
            {
                Directory.CreateDirectory(dir!);
            }

            var path = Path.Combine(dir, $"{DateTime.Now.Ticks}.png");
            await File.WriteAllBytesAsync(path, bytes, stoppingToken);
            
            _logger.LogInformation("Новые обои сохранены");

            WallpaperChanger.Set(path);
            _logger.LogInformation("Обои обновлены: {Path}", path);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Произошла ошибка при обновлении обоев");
        }
    }

    private double NextDouble(Random rnd, double min, double max)
        => min + rnd.NextDouble() * (max - min);
}