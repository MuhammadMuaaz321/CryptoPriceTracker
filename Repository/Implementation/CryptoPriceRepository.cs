using Data.Data;
using Data.Models;
using Microsoft.EntityFrameworkCore;
using Repository.Interface;

namespace Repository.Implementation
{
    public class CryptoPriceRepository : ICryptoPriceRepository
    {
        private readonly ApplicationDbContext _dbContext;

        public CryptoPriceRepository(ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<List<CryptoAsset>> GetAllCryptoAssetAsync()
        {
            return await _dbContext.CryptoAssets
                .Include(x=>x.PriceHistory)
                .OrderBy(x => x.Symbol)
                .ToListAsync();
        }
        public async Task<CryptoAsset> GetByExternalIdAsync(string externalId)
        {
            return await _dbContext.CryptoAssets
                .Include(a => a.PriceHistory)
                .FirstOrDefaultAsync(a => a.ExternalId == externalId);
        }

        public async Task AddAsync(CryptoAsset asset)
        {
            await _dbContext.CryptoAssets.AddAsync(asset);
        }

        public async Task SaveChangesAsync()
        {
            await _dbContext.SaveChangesAsync();
        }
    }
}
