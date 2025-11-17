using Data.DTOs;

namespace Services.Interface
{
    public interface ICryptoPriceService
    {
        Task<ResponseDto<List<CryptoAssetPriceDto>>> GetUpdatedPricesAsync();
        Task<ResponseDto<string>> UpdatePricesAsync();
        //Task<ResponseDto<List<CryptoAssetPriceDto>>> GetLatestPricesAsync();
    }
}
