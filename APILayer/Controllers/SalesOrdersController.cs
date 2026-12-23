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
    [Authorize(Roles = "Admin, SalesManager")]
    [EnableRateLimiting("concurrency")]
    public class SalesOrdersController(ISalesOrdersService salesOrdersService, ILogger<SalesOrdersController> logger) : ControllerBase
    {
        private readonly ISalesOrdersService _salesOrdersService = salesOrdersService;
        private readonly ILogger<SalesOrdersController> _logger = logger;

        [HttpGet("SalesOrders")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _salesOrdersService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("CreateSalesOrder")]
        public async Task<IActionResult> CreateSalesOrder([FromBody] CreateSalesOrderDTO data)
        {
            _logger.LogInformation("CreateSalesOrder endpoint running.");

            if (data.Quantity <= 0 || data.ProductID <= 0)

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Product ID and quantity must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("CreateSalesOrder method called.");

                var result = await _salesOrdersService.CreateSalesOrder(data);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and sales order has been created successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Model = result.Model
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the sales order hasn't been created.");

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

        [HttpPut("ConfirmSalesOrder/{salesOrderID}")]
        public async Task<IActionResult> ConfirmSalesOrder([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("ConfirmSalesOrder endpoint running.");

            if (salesOrderID <= 0)

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order ID must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("ConfirmSalesOrder method called.");

                var result = await _salesOrdersService.ConfirmSalesOrder(salesOrderID);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and sales order has been confirmed successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Message = "Sales order has been confirmed successfully."
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the sales order hasn't been confirmed.");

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

        [HttpPut("CancelSalesOrder/{salesOrderID}")]
        public async Task<IActionResult> CancelSalesOrder([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("CancelSalesOrder endpoint running.");

            if (salesOrderID <= 0)

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order ID must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("CancelSalesOrder method called.");

                var result = await _salesOrdersService.CancelSalesOrder(salesOrderID);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and sales order has been cancelled successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Message = "Sales order has been cancelled successfully."
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the sales order hasn't been cancelled.");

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

        [HttpGet("GetSalesOrderDetails/{salesOrderID}")]
        public async Task<IActionResult> GetSalesOrderDetails([FromRoute] int salesOrderID)
        {
            if (salesOrderID <= 0)

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order ID must be greater than zero."
                });

            var result = await _salesOrdersService.GetSalesOrderDetails(salesOrderID);

            return result is not null ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result
            }) : BadRequest(new APIResponse
            {
                StatusCode = 400,
                Succeeded = false,
                Model = result
            });
        }
    }
}