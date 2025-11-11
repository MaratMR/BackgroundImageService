using Quartz;

namespace BackgroundImageService.Services;

public class WallpaperJob : IJob
{
    private readonly ILogger<WallpaperJob> _logger;
    private readonly IConfiguration _configuration;
    
    private static readonly string[] Times   = ["sunrise", "noon", "golden hour", "blue hour", "midnight"];
    private static readonly string[] Weather = ["clear", "foggy", "rainy", "snowy", "stormy"];
    private static readonly string[] Palette = ["pastel", "neon", "sepia and teal", "muted earth", "monochrome"];
    private static readonly string[] Camera  = ["wide shot", "panoramic", "isometric", "top-down", "telephoto compression"];
    private static readonly string[] Medium  = ["watercolor", "oil paint", "film photograph", "ink illustration", "low-poly render"];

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

            var time = NextString(random, Times);
            var weather = NextString(random, Weather);
            var palette = NextString(random, Palette);
            var camera = NextString(random, Camera);
            var medium = NextString(random, Medium);
            var prompt = $"cinematic {time} {weather} landscape, {palette} palette, {camera}, {medium}, widescreen 16:9, minimal clutter";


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

    private string NextString(Random rnd, string[] words)
        => words[rnd.Next(words.Length)];
}