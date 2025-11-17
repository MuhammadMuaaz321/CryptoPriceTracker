using Data.DTOs;
using Microsoft.Extensions.Configuration;
using Services.Interface;
using System.Text.Json;

namespace Services.Implementation
{
    public class CoinGeckoService : ICoinGeckoService
    {

        private readonly HttpClient _httpClient;
        private readonly string _marketDataUrl;
        private readonly string _apiKey;

        public CoinGeckoService(HttpClient httpClient, IConfiguration configuration)
        {
            _httpClient = httpClient;
            _marketDataUrl = configuration["CoinGecko:MarketDataUrl"];
            _apiKey = configuration["CoinGecko:ApiKey"];
        }

        public async Task<ResponseDto<List<CoinMarketDto>>> GetMarketDataAsync()
        {
            var result = new ResponseDto<List<CoinMarketDto>>
            {
                IsSuccess = false,
                Data = new List<CoinMarketDto>()
            };

            try
            {
                var request = new HttpRequestMessage(HttpMethod.Get, _marketDataUrl);
                if (!string.IsNullOrEmpty(_apiKey))
                {
                    request.Headers.Add("x-cg-demo-api-key", _apiKey);
                }
               
                var response = await _httpClient.SendAsync(request);

                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync();

                    result.Message =
                        $"CoinGecko API returned {response.StatusCode}. Reason: {response.ReasonPhrase}. Body: {body}";

                    return result;
                }

                var json = await response.Content.ReadAsStringAsync();

                try
                {
                    var coins = JsonSerializer.Deserialize<List<CoinMarketDto>>(json,
                        new JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                    result.IsSuccess = true;
                    result.Data = coins ?? new List<CoinMarketDto>();
                    result.Message = "Data fetched successfully.";

                    return result;
                }
                catch (JsonException jsonEx)
                {
                    result.Message = $"Invalid JSON from CoinGecko: {jsonEx.Message}";
                    return result;
                }
            }
            catch (HttpRequestException httpEx)
            {
                result.Message = $"Network error while contacting CoinGecko: {httpEx.Message}";
                return result;
            }
            catch (TaskCanceledException timeoutEx)
            {
                result.Message = $"CoinGecko request timed out: {timeoutEx.Message}";
                return result;
            }
            catch (Exception ex)
            {
                result.Message = $"Unexpected error in GetMarketDataAsync: {ex.Message}";
                return result;
            }
        }


    }
}
