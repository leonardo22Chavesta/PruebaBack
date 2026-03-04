using Application.Core.Services.Interfaces;
using Application.Products.Dto;
using Microsoft.Extensions.Caching.Memory;
using System.Text.Json;

namespace Application.Core.Services
{
    public class CoreMethodService(HttpClient httpClient,IMemoryCache cache) : ICoreMethodService
    {
        private readonly HttpClient _httpClient = httpClient;
        private readonly IMemoryCache _cache = cache;

        public decimal CalculateFinalPrice(decimal price, int discount)
        {
            return price * (100 - discount) / 100m;
        }

        public async Task<int> GetDiscountAsync(int productId)
        {
            try
            {
                var response = await _httpClient.GetAsync($"https://69a7616d2cd1d05526908cad.mockapi.io/producto/{productId}");

                if (!response.IsSuccessStatusCode)
                    return 0;

                var json = await response.Content.ReadAsStringAsync();

                var product = JsonSerializer.Deserialize<ExternalProductResponse>(
                    json,
                    new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (product == null)
                    return 0;

                if (product.Discount < 0 || product.Discount > 100)
                    return 0;

                return product.Discount;
            }
            catch
            {
                return 0; 
            }
        }

        public string GetStatusName(int status)
        {
            var dictionary = _cache.GetOrCreate("ProductStatus", entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5);

                return new Dictionary<int, string>{
                    { 1, "Active" },
                    { 0, "Inactive" }
                };
            });

            return dictionary.ContainsKey(status) ? dictionary[status] : "Unknown";
        }
    }
}
