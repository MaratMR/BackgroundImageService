using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace BackgroundImageService.Services;

public static class HuggingFaceClient
{
    public static async Task<byte[]> GenerateAsync(
        string hfToken,
        string modelId,
        string prompt,
        int width = 1920,
        int height = 1080,
        long? seed = null,
        double guidanceScale = 4.5,
        int numInferenceSteps = 28,
        CancellationToken ct = default)
    {
        ct.ThrowIfCancellationRequested();
        
        using var client = new HttpClient();

        var request = new HttpRequestMessage(HttpMethod.Post, "https://router.huggingface.co/nebius/v1/images/generations");
        request.Headers.Add("Authorization", "Bearer " + hfToken);

        var payload = new {
            response_format = "b64_json",
            prompt,
            model = modelId,
            width,
            height,
            seed,
            guidance_scale = guidanceScale,
            num_inference_steps = numInferenceSteps,
        };

        var content = new StringContent(JsonSerializer.Serialize(payload), Encoding.UTF8, "application/json");
        request.Content = content;

        var resp = await client.SendAsync(request, ct);

        resp.EnsureSuccessStatusCode();
        var respModel = await resp.Content.ReadFromJsonAsync<HuggingFaceResponse>(cancellationToken: ct);

        return Convert.FromBase64String(respModel.data.Single().b64_json);
    }
    
    private class HuggingFaceResponse
    {
        public string id { get; set; }
        public SingleData[] data { get; set; }
    }

    private class SingleData
    {
        public string b64_json { get; set; }
        public string url { get; set; }
    }
}