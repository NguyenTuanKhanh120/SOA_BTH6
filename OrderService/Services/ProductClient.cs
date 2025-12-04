using System.Net.Http.Headers;
using System.Text.Json;
using OrderService.Services;

using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

public class ProductClient : IProductClient
{
    private readonly HttpClient _http;
    public ProductClient(HttpClient http) => _http = http;

    private void SetToken(string? token)
    {
        _http.DefaultRequestHeaders.Authorization =
            string.IsNullOrEmpty(token) ? null : new AuthenticationHeaderValue("Bearer", token);
    }

    public async Task<ProductDto?> GetProductAsync(int productId, string? token = null)
    {
        SetToken(token);
        var resp = await _http.GetAsync($"/api/Products/{productId}");
        if (!resp.IsSuccessStatusCode) return null;
        return await resp.Content.ReadFromJsonAsync<ProductDto>();
    }

    public async Task<bool> DecrementStockAsync(int productId, int quantity, string? token = null)
    {
        SetToken(token);
        var content = new StringContent(JsonSerializer.Serialize(quantity), Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync($"/api/Products/{productId}/decrement", content);
        return resp.IsSuccessStatusCode;
    }

    public async Task<bool> IncrementStockAsync(int productId, int quantity, string? token = null)
    {
        SetToken(token);
        var content = new StringContent(JsonSerializer.Serialize(quantity), Encoding.UTF8, "application/json");
        var resp = await _http.PostAsync($"/api/Products/{productId}/increment", content);
        return resp.IsSuccessStatusCode;
    }
}

