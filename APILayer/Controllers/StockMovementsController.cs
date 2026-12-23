using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.Statics.FilteringAndSorting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin, WarehouseManager")]
    [EnableRateLimiting("sliding")]
    public class StockMovementsController(IStockMovementsService stockMovementsService) : ControllerBase
    {
        private readonly IStockMovementsService _stockMovementsService = stockMovementsService;

        [HttpGet("StockMovements")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _stockMovementsService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpGet("GetProductStockMovement/{productID}")]
        public async Task<IActionResult> GetProductStockMovement([FromRoute] int productID)
        {
            if (productID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            var result = await _stockMovementsService.GetProductStockMovements(productID);

            return result.Succeeded ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                StatusCode = 400,
                Succeeded = false,
                Message = result.Error
            });
        }

        [HttpGet("GetRawMaterialStockMovement/{productID}")]
        public async Task<IActionResult> GetRawMaterialStockMovement([FromRoute] int productID)
        {
            if (productID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            var result = await _stockMovementsService.GetRawMaterialStockMovements(productID);

            return result is not null ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                StatusCode = 400,
                Succeeded = false,
                Message = result.Error
            });
        }
    }
}
