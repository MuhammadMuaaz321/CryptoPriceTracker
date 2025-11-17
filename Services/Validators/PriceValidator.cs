using Data.Models;

namespace Services.Validators
{
    public static class PriceValidator
    {
        public static bool ShouldSavePrice(decimal newPrice, DateTime date, ICollection<CryptoPriceHistory> history)
        {
            if (newPrice <= 0) return false;
            return !history.Any(h => h.Date.Date == date.Date && h.Price == newPrice);
        }
    }
}