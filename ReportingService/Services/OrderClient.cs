using System.Net.Http.Headers;
using System.Text.Json;

namespace ReportingService.Services
{
    public class OrderClient : IOrderClient
    {
        private readonly HttpClient _http;
        public OrderClient(HttpClient http) => _http = http;

        public async Task<OrderDto?> GetOrderAsync(int id, string? token = null)
        {
            if (!string.IsNullOrEmpty(token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var resp = await _http.GetAsync($"/api/Orders/{id}");
            if (!resp.IsSuccessStatusCode) return null;
            var stream = await resp.Content.ReadAsStreamAsync();
            var dto = await JsonSerializer.DeserializeAsync<OrderDto>(stream, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            return dto;
        }
    }
}
