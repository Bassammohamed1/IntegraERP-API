using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using DomainLayer.Statics.FilteringAndSorting;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin, WarehouseManager")]
    [EnableRateLimiting("concurrency")]
    public class PurchaseOrdersController(IPurchaseOrdersService purchaseOrdersService, ILogger<PurchaseOrdersController> logger) : ControllerBase
    {
        private readonly IPurchaseOrdersService _purchaseOrdersService = purchaseOrdersService;
        private readonly ILogger<PurchaseOrdersController> _logger = logger;

        [HttpGet("PurchaseOrders")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _purchaseOrdersService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("CreatePurchaseOrder")]
        public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDTO data)
        {
            _logger.LogInformation("CreatePurchaseOrder endpoint running.");

            if (data.Quantity <= 0 || data.RawMaterialID <= 0 || data.SupplierID <= 0)

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Raw material ID, quantity and supplier ID must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("CreatePurchaseOrder method called.");

                var result = await _purchaseOrdersService.CreatePurchaseOrder(data);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and purchase order has been created successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Model = result.Model
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the purchase order hasn't been created.");

                    return BadRequest(new APIResponse
                    {
                        StatusCode = 400,
                        Succeeded = false,
                        Message = result.Error
                    });
                }
            }

            return BadRequest();
        }

        [HttpPut("ApprovePurchaseOrder/{purchaseOrderID:int}")]
        public async Task<IActionResult> ApprovePurchaseOrder([FromRoute] int purchaseOrderID)
        {
            _logger.LogInformation("ApprovePurchaseOrder endpoint running.");

            if (purchaseOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            _logger.LogInformation("ApprovePurchaseOrder method called.");

            var result = await _purchaseOrdersService.ApprovePurchaseOrder(purchaseOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and purchase order has been approved successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = "Purchase order has been approved successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the purchase order hasn't been approved.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("CancelPurchaseOrder/{purchaseOrderID:int}")]
        public async Task<IActionResult> CancelPurchaseOrder([FromRoute] int purchaseOrderID)
        {
            _logger.LogInformation("CancelPurchaseOrder endpoint running.");

            if (purchaseOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            _logger.LogInformation("CancelPurchaseOrder method called.");

            var result = await _purchaseOrdersService.CancelPurchaseOrder(purchaseOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and purchase order has been cancelled successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = "Purchase order has been cancelled successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the purchase order hasn't been cancelled.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpGet("GetPurchaseOrderDetails/{purchaseOrderID:int}")]
        public async Task<IActionResult> GetPurchaseOrderDetails([FromRoute] int purchaseOrderID)
        {
            if (purchaseOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            var result = await _purchaseOrdersService.GetPurchaseOrderDetails(purchaseOrderID);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Model = result
            });
        }
    }
}