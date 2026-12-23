using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin, WarehouseManager")]
    [EnableRateLimiting("concurrency")]
    public class GoodsController(IGoodsService goodsService, ILogger<GoodsController> logger) : ControllerBase
    {
        private readonly IGoodsService _goodsService = goodsService;
        private readonly ILogger<GoodsController> _logger = logger;

        [HttpPost("ReceiveGoods/{purchaseOrderID:int}")]
        public async Task<IActionResult> ReceiveGoods([FromRoute] int purchaseOrderID, [FromQuery] int rawMaterialID, [FromQuery] int quantity)
        {
            _logger.LogInformation("ReceiveGoods endpoint running.");

            if (purchaseOrderID <= 0 || rawMaterialID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Purchase order ID, raw material ID, and quantity must be greater than zero."
                });

            _logger.LogInformation("ReceiveGoods method called.");

            var result = await _goodsService.ReceiveGoods(purchaseOrderID, rawMaterialID, quantity);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and goods have been recieved and stock has been updated successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = "Goods have been recieved and stock has been updated successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the goods haven't been recieved.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }
    }
}