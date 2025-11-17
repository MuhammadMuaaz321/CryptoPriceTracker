using Data.DTOs;
using Data.Models;
using Repository.Interface;
using Services.Enums;
using Services.Interface;
using Services.Validators;

namespace Services.Implementation
{
    public class CryptoPriceService : ICryptoPriceService
    {
        private readonly ICryptoPriceRepository _cryptoRepo;
        private readonly ICoinGeckoService _coinGeckoService;

        public CryptoPriceService(ICryptoPriceRepository cryptoRepo, ICoinGeckoService coinGeckoService)
        {
            _cryptoRepo = cryptoRepo;
            _coinGeckoService = coinGeckoService;
        }
        public async Task<ResponseDto<List<CryptoAssetPriceDto>>> GetUpdatedPricesAsync()
        {
            var response = new ResponseDto<List<CryptoAssetPriceDto>>
            {
                IsSuccess = false,
                Data = new List<CryptoAssetPriceDto>()
            };

            try
            {
                var updateResult = await UpdatePricesAsync();

                if (!updateResult.IsSuccess)
                {
                    response.Message = $"Failed to update prices: {updateResult.Message}";
                    return response;
                }

                var assets = await _cryptoRepo.GetAllCryptoAssetAsync();

                if (assets == null || !assets.Any())
                {
                    response.Message = "No crypto assets found after update.";
                    return response;
                }

                response.Data = assets
                    .Where(a => a.PriceHistory != null && a.PriceHistory.Any())
                    .Select(a =>
                    {
                        var ordered = a.PriceHistory.OrderByDescending(p => p.Date).ToList();
                        var current = ordered.ElementAt(0);
                        var previous = ordered.ElementAtOrDefault(1);

                        decimal? percentageChange = null;
                        PriceTrend trend = PriceTrend.Unknown;

                        if (previous != null && previous.Price != 0)
                        {
                            percentageChange = ((current.Price - previous.Price) / previous.Price) * 100;

                            trend = current.Price > previous.Price ? PriceTrend.Up
                                : current.Price < previous.Price ? PriceTrend.Down
                                : PriceTrend.Unchanged;
                        }

                        return new CryptoAssetPriceDto
                        {
                            Name = a.Name,
                            Symbol = a.Symbol,
                            ExternalId = a.ExternalId,
                            IconUrl = a.IconUrl,
                            Currency = "USD",
                            CurrentPrice = current.Price,
                            LastUpdated = current.Date,
                            PercentageChange = Math.Round(percentageChange ?? 0, 2),
                            Trend = trend
                        };
                    })
                    .ToList();

                response.IsSuccess = true;
                response.Message = "Latest prices fetched, updated successfully.";

                return response;
            }
            catch (Exception ex)
            {
                response.Message = $"Error fetching updated prices: {ex.Message}";
                return response;
            }
        }

        public async Task<ResponseDto<string>> UpdatePricesAsync()
        {
            try
            {
                var marketDataResponse = await _coinGeckoService.GetMarketDataAsync();

                // if API failed
                if (!marketDataResponse.IsSuccess || marketDataResponse.Data == null)
                {
                    return new ResponseDto<string>
                    {
                        IsSuccess = false,
                        Message = marketDataResponse.Message ?? "Failed to fetch market data from CoinGecko",
                        Data = null
                    };
                }

                var coins = marketDataResponse.Data;

                // Fetch all existing assets
                var existingAssets = await _cryptoRepo.GetAllCryptoAssetAsync();
                var assetDict = existingAssets.ToDictionary(a => a.ExternalId, a => a);

                foreach (var coin in coins)
                {
                    if (!assetDict.TryGetValue(coin.id, out var asset))
                    {
                        // New coin
                        asset = new CryptoAsset
                        {
                            ExternalId = coin.id,
                            Name = coin.name,
                            Symbol = coin.symbol,
                            IconUrl = coin.image,
                            PriceHistory = new List<CryptoPriceHistory>()
                        };

                        await _cryptoRepo.AddAsync(asset);
                        assetDict[coin.id] = asset;
                    }
                    else
                    {
                        // Update existing coin info
                        asset.Name = coin.name;
                        asset.Symbol = coin.symbol;
                        asset.IconUrl = coin.image;

                        asset.PriceHistory ??= new List<CryptoPriceHistory>();
                    }

                    // Price validation logic
                    bool shouldSavePrice = PriceValidator.ShouldSavePrice(
                        coin.current_price,
                        coin.last_updated,
                        asset.PriceHistory
                    );

                    if (shouldSavePrice)
                    {
                        asset.PriceHistory.Add(new CryptoPriceHistory
                        {
                            Price = coin.current_price,
                            Date = coin.last_updated
                        });
                    }
                }

                // Save DB changes
                await _cryptoRepo.SaveChangesAsync();

                return new ResponseDto<string>
                {
                    IsSuccess = true,
                    Message = "Prices updated successfully.",
                    Data = "OK"
                };
            }
            catch (Exception ex)
            {
                return new ResponseDto<string>
                {
                    IsSuccess = false,
                    Message = $"Error updating prices: {ex.Message}",
                    Data = null
                };
            }
        }

    }
}