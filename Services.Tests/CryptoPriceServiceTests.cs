using Data.DTOs;
using Data.Models;
using Moq;
using Repository.Interface;
using Services.Implementation;
using Services.Interface;

namespace Services.Tests
{
    public class CryptoPriceServiceTests
    {
        private readonly Mock<ICryptoPriceRepository> _cryptoRepoMock;
        private readonly Mock<ICoinGeckoService> _coinGeckoServiceMock;
        private readonly CryptoPriceService _service;

        public CryptoPriceServiceTests()
        {
            _cryptoRepoMock = new Mock<ICryptoPriceRepository>();
            _coinGeckoServiceMock = new Mock<ICoinGeckoService>();
            _service = new CryptoPriceService(_cryptoRepoMock.Object, _coinGeckoServiceMock.Object);
        }

        [Fact]
        public async Task GetUpdatedPricesAsync_ReturnsLatestPrices_WhenAssetsExist()
        {
            // Arrange
            var coinHistory = new List<CryptoPriceHistory>
            {
                new CryptoPriceHistory { Price = 100, Date = DateTime.UtcNow.AddMinutes(-5) },
                new CryptoPriceHistory { Price = 95, Date = DateTime.UtcNow.AddMinutes(-10) }
            };

            var cryptoAssets = new List<CryptoAsset>
            {
                new CryptoAsset
                {
                    Name = "Bitcoin",
                    Symbol = "BTC",
                    ExternalId = "bitcoin",
                    IconUrl = "http://icon.url",
                    PriceHistory = coinHistory
                }
            };

            _cryptoRepoMock.Setup(r => r.GetAllCryptoAssetAsync())
                .ReturnsAsync(cryptoAssets);

            _cryptoRepoMock.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            var marketData = new List<CoinMarketDto>
            {
                new CoinMarketDto
                {
                    id = "bitcoin",
                    name = "Bitcoin",
                    symbol = "BTC",
                    image = "http://icon.url",
                    current_price = 100,
                    last_updated = DateTime.UtcNow
                }
            };

            _coinGeckoServiceMock.Setup(s => s.GetMarketDataAsync())
                .ReturnsAsync(new ResponseDto<List<CoinMarketDto>>
                {
                    IsSuccess = true,
                    Data = marketData
                });

            // Act
            var result = await _service.GetUpdatedPricesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Data);
            Assert.Equal("Bitcoin", result.Data[0].Name);
            Assert.Equal(100, result.Data[0].CurrentPrice);
        }

        [Fact]
        public async Task UpdatePricesAsync_ReturnsFailure_WhenCoinGeckoFails()
        {
            // Arrange
            _coinGeckoServiceMock.Setup(s => s.GetMarketDataAsync())
                .ReturnsAsync(new ResponseDto<List<CoinMarketDto>>
                {
                    IsSuccess = false,
                    Message = "API error"
                });

            // Act
            var result = await _service.UpdatePricesAsync();

            // Assert
            Assert.False(result.IsSuccess);
            Assert.Equal("API error", result.Message);
        }

        [Fact]
        public async Task UpdatePricesAsync_AddsNewAsset_WhenAssetDoesNotExist()
        {
            // Arrange
            var marketData = new List<CoinMarketDto>
            {
                new CoinMarketDto
                {
                    id = "ethereum",
                    name = "Ethereum",
                    symbol = "ETH",
                    image = "http://icon.eth",
                    current_price = 2000,
                    last_updated = DateTime.UtcNow
                }
            };

            _coinGeckoServiceMock.Setup(s => s.GetMarketDataAsync())
                .ReturnsAsync(new ResponseDto<List<CoinMarketDto>> { IsSuccess = true, Data = marketData });

            _cryptoRepoMock.Setup(r => r.GetAllCryptoAssetAsync())
                .ReturnsAsync(new List<CryptoAsset>());

            _cryptoRepoMock.Setup(r => r.AddAsync(It.IsAny<CryptoAsset>()))
                .Returns(Task.CompletedTask);

            _cryptoRepoMock.Setup(r => r.SaveChangesAsync())
                .Returns(Task.CompletedTask);

            // Act
            var result = await _service.UpdatePricesAsync();

            // Assert
            Assert.True(result.IsSuccess);
            _cryptoRepoMock.Verify(r => r.AddAsync(It.Is<CryptoAsset>(a => a.ExternalId == "ethereum")), Times.Once);
        }
    }
}
