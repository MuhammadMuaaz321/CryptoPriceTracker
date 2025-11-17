using Data.Models;

namespace Repository.Interface
{
    public interface ICryptoPriceRepository
    {
        Task<CryptoAsset> GetByExternalIdAsync(string externalId);
        Task AddAsync(CryptoAsset asset);
        Task SaveChangesAsync();
        Task<List<CryptoAsset>> GetAllCryptoAssetAsync();
    }
}
