using Services.Enums;
using System.Text.Json.Serialization;

namespace Data.DTOs
{
    public class CryptoAssetPriceDto
    {
        public string Name { get; set; }
        public string Symbol { get; set; }
        public string ExternalId { get; set; }
        public string IconUrl { get; set; }
        public string Currency { get; set; }
        public decimal CurrentPrice { get; set; }
        public DateTime LastUpdated { get; set; }
        public PriceTrend Trend { get; set; }
        public decimal? PercentageChange { get; set; }
    }

}
