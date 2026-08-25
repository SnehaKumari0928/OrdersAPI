namespace OrdersAPI.Infrastructure
{
    public interface IPricingClient
    {
        Task<decimal> GetCurrentDiscountRateAsync(string sku, CancellationToken cancellationToken = default);

    }

    public class HttpPricingClient : IPricingClient
    {
        private readonly HttpClient _httpClient;


        public HttpPricingClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<decimal> GetCurrentDiscountRateAsync(string sku, CancellationToken cancellationToken = default)
        {
            var response = await _httpClient.GetAsync($"/api/pricing/{sku}/discount", cancellationToken);

            response.EnsureSuccessStatusCode();

            var content = await response.Content.ReadAsStringAsync();
            return decimal.Parse(content);
        }
    }
}
