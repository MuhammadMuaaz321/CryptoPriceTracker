using Microsoft.AspNetCore.Mvc;
using Services.Interface;

namespace CryptoPriceTracker.Api.Controllers
{
    [ApiController]
    [Route("api/crypto")]
    public class CryptoController : ControllerBase
    {
        private readonly ICryptoPriceService _service;

        // Constructor with dependency injection of the service
        public CryptoController(ICryptoPriceService service)
        {
            _service = service;
        }

        /// <summary>
        /// TODO: Implement logic to call the UpdatePricesAsync method from the service
        /// This endpoint should trigger a price update by fetching prices from the CoinGecko API
        /// and saving them in the database through the service logic.
        /// </summary>
        /// <returns>200 OK with a confirmation message once done</returns>
        [HttpPost("update-prices")]
        public async Task<IActionResult> UpdatePrices()
        {

            var response = await _service.UpdatePricesAsync();

            if (response.IsSuccess)
                return Ok(response);

            return BadRequest(response);
        }

        /// <summary>
        /// TODO: Implement an endpoint to return the latest prices per crypto asset.
        /// This will allow the frontend to display the most recent data saved in the database.
        /// </summary>
        /// <returns>A list of assets and their latest recorded price</returns>
        [HttpGet("latest-prices")]
        public async Task<IActionResult> GetLatestPrices()
        {
            var response = await _service.GetUpdatedPricesAsync();

            if (response.IsSuccess)
                return Ok(response);

            // Return 400 with proper message if something went wrong
            return BadRequest(response);
        }
    }
}