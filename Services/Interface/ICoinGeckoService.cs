using Data.DTOs;

namespace Services.Interface
{
    public interface ICoinGeckoService
    {
        Task<ResponseDto<List<CoinMarketDto>>> GetMarketDataAsync();
    }
}
