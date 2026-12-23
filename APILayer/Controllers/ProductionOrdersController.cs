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
    [Authorize(Roles = "Admin, ProductionManager")]
    [EnableRateLimiting("concurrency")]
    public class ProductionOrdersController(IProductionOrdersService productionOrdersSevice, ILogger<ProductionOrdersController> logger) : ControllerBase
    {
        private readonly IProductionOrdersService _productionOrdersSevice = productionOrdersSevice;
        private readonly ILogger<ProductionOrdersController> _logger = logger;

        [HttpGet("ProductionOrders")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _productionOrdersSevice.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("CreateProductionOrder/{productID}")]
        public async Task<IActionResult> CreateProductionOrder([FromRoute] int productID, [FromQuery] int quantity)
        {
            _logger.LogInformation("CreateProductionOrder endpoint running.");

            if (productID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID and quantity must be greater than zero."
                });

            _logger.LogInformation("CreateProductionOrder method called");

            var result = await _productionOrdersSevice.CreateProductionOrder(productID, quantity);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and production order has been created successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 201,
                    Model = result.Model
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the production order hasn't been created.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("StartProduction/{productionOrderID}")]
        public async Task<IActionResult> StartProduction([FromRoute] int productionOrderID)
        {
            _logger.LogInformation("StartProduction endpoint running.");

            if (productionOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Production order ID must be greater than zero."
                });

            _logger.LogInformation("StartProduction method called");

            var result = await _productionOrdersSevice.StartProduction(productionOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and production of the order with id: {productionOrderID} has been started successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Production of the order with id: {productionOrderID} has been started successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the production of the order with id: {productionOrderID} hasn't been started.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("CompleteProduction/{productionOrderID}")]
        public async Task<IActionResult> CompleteProduction([FromRoute] int productionOrderID)
        {
            _logger.LogInformation("CompleteProduction endpoint running.");

            if (productionOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Production order ID must be greater than zero."
                });

            _logger.LogInformation("CompleteProduction method called");

            var result = await _productionOrdersSevice.CompleteProduction(productionOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and production of the order with id: {productionOrderID} has been completed successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Production of the order with id: {productionOrderID} has been completed successfully.",
                    Model = result.Model
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the production of the order with id: {productionOrderID} hasn't been completed.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("CancelProductionOrder/{productionOrderID}")]
        public async Task<IActionResult> CancelProductionOrder([FromRoute] int productionOrderID)
        {
            _logger.LogInformation("CancelProductionOrder endpoint running.");

            if (productionOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Production order ID must be greater than zero."
                });

            _logger.LogInformation("CancelProductionOrder method called");

            var result = await _productionOrdersSevice.CancelProductionOrder(productionOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and production of the order with id: {productionOrderID} has been cancelled successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Production of the order with id: {productionOrderID} has been cancelled successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the production of the order with id: {productionOrderID} hasn't been cancelled.");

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
