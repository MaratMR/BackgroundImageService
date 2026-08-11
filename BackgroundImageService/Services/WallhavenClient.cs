using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json.Serialization;
using System.Threading;
using System.Threading.Tasks;
using System.Web;
using BackgroundImageService.Utils;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace BackgroundImageService.Services;

/// <summary>
/// Клиент для сайта wallhaven.cc
/// </summary>
public class WallHavenClient
{
    private const string BaseUrl = "https://wallhaven.cc/api/v1/search";

    private readonly IConfiguration _configuration;
    private readonly ILogger<WallHavenClient> _logger;

    public WallHavenClient(IConfiguration configuration, ILogger<WallHavenClient> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }
    
    /// <summary>
    /// Получить изображение
    /// </summary>
    /// <param name="token">Токен отмены</param>
    /// <returns>(Массив байтов, Расширение файла)</returns>
    public async Task<(byte[],string)> GetImageAsync(CancellationToken token = default)
    {
        token.ThrowIfCancellationRequested();
        
        using var client = new HttpClient();
        var random = new Random();

        var queryParams = HttpUtility.ParseQueryString(string.Empty);
        foreach (var param in GetQueryParameters())
        {
            queryParams.Add(param.Key, param.Value);
        }
        
        var resp = await client.GetAsync($"{BaseUrl}?{queryParams}", token);
        resp.EnsureSuccessStatusCode();
        
        var respModel = await resp.Content.ReadFromJsonAsync<WallHavenResponse>(cancellationToken: token);

        if (respModel.Data.Length == 0)
        {
            _logger.LogError("Не найдены изображения");
            return (null, null);
        }
        
        var imageIndex = random.Next(respModel.Data.Length);
        var imageUrl = respModel.Data[imageIndex].Path;

        var imageResp = await client.GetAsync(imageUrl, token);
        imageResp.EnsureSuccessStatusCode();
        
        var extension = imageUrl.Split('.').Last();

        return (await imageResp.Content.ReadAsByteArrayAsync(token), extension);
    }

    /// <summary>
    /// Получить параметры для запроса
    /// </summary>
    /// <returns>Словарь с ключами и значениями</returns>
    /// <remarks>https://wallhaven.cc/help/api</remarks>
    private Dictionary<string, string> GetQueryParameters()
    {
        var section = _configuration.GetSection("WallHaven");
        var result = new Dictionary<string, string>();
        
        var children = section.GetChildren()
            .Where(x => x.GetChildren().Any() || !string.IsNullOrEmpty(x.Value));

        foreach (var child in children)
        {
            switch (child.Key)
            {
                case "Tag":
                    result["q"] = child.Value;
                    break;
                
                case "Sorting":
                    result["sorting"] = child.Value;
                    break;
                
                case "Order":
                    result["order"] = child.Value;
                    break;
                
                case "TopRange":
                    result["topRange"] = child.Value;
                    break;
                
                case "Resolution":
                    result["resolutions"] = child.Value;
                    break;
                
                case "Ratio":
                    result["ratios"] = child.Value;
                    break;
                
                case "Categories":
                    var categories = "";
                    categories += GetBoolValue(child, "general");
                    categories += GetBoolValue(child, "anime");
                    categories += GetBoolValue(child, "people");
                    result["categories"] = categories;
                    break;
                
                case "Purity":
                    var purity = "";
                    purity += GetBoolValue(child, "sfw");
                    purity += GetBoolValue(child, "sketchy");
                    purity += GetBoolValue(child, "nsfw");
                    result["purity"] = purity;
                    break;
                
                case "ApiKey":
                    result["apikey"] = child.Value;
                    break;
                
                case "RandomizeSeed":
                    if (child.Get<bool>())
                    {
                        result["seed"] = RandomStringGenerator.GetRandomString(6);
                    }
                    break;
            }
        }
        
        return result;
    }

    /// <summary>
    /// Получить булево значение в виде "0" или "1"
    /// </summary>
    /// <param name="section">Секция в конфигурации</param>
    /// <param name="key">Ключ значения в секции</param>
    /// <returns></returns>
    private string GetBoolValue(IConfigurationSection section, string key) => section.GetValue(key, false) ? "1" : "0";
    
    private class WallHavenResponse
    {
        [JsonPropertyName("data")]
        public WallHavenImage[] Data { get; set; }
        
        [JsonPropertyName("meta")]
        public WallHavenImageMeta Meta { get; set; }
    }

    private class WallHavenImage
    {
        [JsonPropertyName("id")]
        public string Id { get; set; }
        
        [JsonPropertyName("url")]
        public string Url { get; set; }
        
        [JsonPropertyName("short_url")]
        public string ShortUrl { get; set; }
        
        [JsonPropertyName("views")]
        public long Views { get; set; }
        
        [JsonPropertyName("favorites")]
        public long Favorites { get; set; }
        
        [JsonPropertyName("purity")]
        public string Purity { get; set; }
        
        [JsonPropertyName("category")]
        public string Category { get; set; }
        
        [JsonPropertyName("dimension_x")]
        public int DimensionX { get; set; }
        
        [JsonPropertyName("dimension_y")]
        public int DimensionY { get; set; }
        
        [JsonPropertyName("resolution")]
        public string Resolution { get; set; }
        
        [JsonPropertyName("ratio")]
        public string Ratio { get; set; }
        
        [JsonPropertyName("file_size")]
        public long FileSize { get; set; }
        
        [JsonPropertyName("file_type")]
        public string FileType { get; set; }
        
        [JsonPropertyName("created_at")]
        public string CreatedAt { get; set; }
        
        [JsonPropertyName("colors")]
        public string[] Colors { get; set; }
        
        [JsonPropertyName("path")]
        public string Path { get; set; }
    }
    
    private class WallHavenImageMeta
    {
        [JsonPropertyName("current_page")]
        public int CurrentPage { get; set; }
        
        [JsonPropertyName("last_page")]
        public int LastPage { get; set; }
        
        [JsonPropertyName("per_page")]
        public int PerPage { get; set; }
        
        [JsonPropertyName("total")]
        public long Total { get; set; }
        
        [JsonPropertyName("query")]
        public string Query { get; set; }
        
        [JsonPropertyName("seed")]
        public string Seed { get; set; }
    }
}