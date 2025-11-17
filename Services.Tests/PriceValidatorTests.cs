using Data.Models;
using Services.Validators;

namespace Services.Tests
{
    public class PriceValidatorTests
    {
        [Fact]
        public void ShouldSavePrice_ReturnsFalse_WhenPriceIsZeroOrNegative()
        {
            // Arrange
            var history = new List<CryptoPriceHistory>();

            // Act
            bool resultZero = PriceValidator.ShouldSavePrice(0, DateTime.UtcNow, history);
            bool resultNegative = PriceValidator.ShouldSavePrice(-10, DateTime.UtcNow, history);

            // Assert
            Assert.False(resultZero);
            Assert.False(resultNegative);
        }

        [Fact]
        public void ShouldSavePrice_ReturnsFalse_WhenPriceAlreadyExistsForSameDate()
        {
            // Arrange
            var date = DateTime.UtcNow;
            var history = new List<CryptoPriceHistory>
            {
                new CryptoPriceHistory { Price = 100, Date = date }
            };

            // Act
            bool result = PriceValidator.ShouldSavePrice(100, date, history);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public void ShouldSavePrice_ReturnsTrue_WhenPriceIsNewOrDifferentDate()
        {
            // Arrange
            var history = new List<CryptoPriceHistory>
            {
                new CryptoPriceHistory { Price = 100, Date = DateTime.UtcNow.AddDays(-1) }
            };

            // Act
            bool resultNewPrice = PriceValidator.ShouldSavePrice(105, DateTime.UtcNow, history);
            bool resultNewDate = PriceValidator.ShouldSavePrice(100, DateTime.UtcNow, history);

            // Assert
            Assert.True(resultNewPrice);
            Assert.True(resultNewDate);
        }

        [Fact]
        public void ShouldSavePrice_HandlesEmptyHistory()
        {
            // Arrange
            var history = new List<CryptoPriceHistory>();

            // Act
            bool result = PriceValidator.ShouldSavePrice(50, DateTime.UtcNow, history);

            // Assert
            Assert.True(result);
        }
    }
}
