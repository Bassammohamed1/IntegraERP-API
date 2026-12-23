using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using DomainLayer.DTOs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin, SalesManager")]
    [EnableRateLimiting("concurrency")]
    public class DeliveriesController(IDeliveriesService deliveriesService, ILogger<DeliveriesController> logger) : ControllerBase
    {
        private readonly IDeliveriesService _deliveriesService = deliveriesService;
        private readonly ILogger<DeliveriesController> _logger = logger;

        [HttpPost("CreateDelivery/{salesOrderID}")]
        public async Task<IActionResult> CreateDelivery([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("CreateDelivery endpoint running.");

            if (salesOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Sales order ID must be greater than zero."
                });

            _logger.LogInformation("CreateDelivery method called.");

            var result = await _deliveriesService.CreateDelivery(salesOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and the delivery for the sales order with id: {salesOrderID} has been created successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 201,
                    Message = $"The delivery for the sales order with id: {salesOrderID} has been created successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the delivery didn't create for the sales order with id: {salesOrderID}.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("ShipDelivery")]
        public async Task<IActionResult> ShipDelivery([FromBody] ShippingDeliveryDTO data)
        {
            _logger.LogInformation("ShipDelivery endpoint running.");

            if (data.SalesOrderID <= 0 || data.ShippingOrderItems.Select(soi => soi.ProductID).Any(i => i <= 0) || data.ShippingOrderItems.Select(soi => soi.Quantity).Any(i => i < 0))
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Quantity must be equal zero or greater and sales order ID and product id must be greater than zero."
                });

            _logger.LogInformation("ShipDelivery method called.");


            var result = await _deliveriesService.ShipDelivery(data);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and the delivery for the sales order with id: {data.SalesOrderID} has been shipped successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"The delivery for the sales order with id: {data.SalesOrderID} has been shipped successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the delivery didn't shipped for the sales order with id: {data.SalesOrderID}.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("CompleteSalesOrderDelivery/{salesOrderID}")]
        public async Task<IActionResult> CompleteSalesOrderDelivery([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("CompleteSalesOrderDelivery endpoint running.");

            if (salesOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Sales order ID must be greater than zero."
                });

            _logger.LogInformation("CompleteSalesOrderDelivery method called.");

            var result = await _deliveriesService.CompleteSalesOrderDelivery(salesOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and the delivery for sales order with id: {salesOrderID} has been completed successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"The delivery for sales order with id: {salesOrderID} has been completed successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the delivery didn't completed for the sales order with id: {salesOrderID}.");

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
