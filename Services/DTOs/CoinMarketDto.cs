namespace Data.DTOs
{
    public class CoinMarketDto
    {
        public string id { get; set; }
        public string symbol { get; set; }
        public string name { get; set; }
        public string image { get; set; }
        public decimal current_price { get; set; }
        public DateTime last_updated { get; set; }
    }
}
