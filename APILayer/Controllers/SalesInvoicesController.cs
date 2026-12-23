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
    [Authorize(Roles = "Admin, SalesManager")]
    [EnableRateLimiting("concurrency")]
    public class SalesInvoicesController(ISalesInvoicesService salesInvoicesService, ILogger<SalesInvoicesController> logger) : ControllerBase
    {
        private readonly ISalesInvoicesService _salesInvoicesService = salesInvoicesService;
        private readonly ILogger<SalesInvoicesController> _logger = logger;

        [HttpGet("SalesInvoices")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _salesInvoicesService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("CreateSalesInvoice/{salesOrderID}")]
        public async Task<IActionResult> CreateSalesInvoice([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("CreateSalesInvoice endpoint running.");

            if (salesOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order id must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("CreateSalesInvoice method called.");

                var result = await _salesInvoicesService.CreateSalesInvoice(salesOrderID);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and sales invoice has been created successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Model = result.Model
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the sales invoice hasn't been created.");

                    return BadRequest(new APIResponse
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Message = result.Error
                    });
                }
            }

            return BadRequest();
        }

        [HttpPut("CancelInvoice/{salesOrderID}")]
        public async Task<IActionResult> CancelInvoice([FromRoute] int salesOrderID)
        {
            _logger.LogInformation("CancelInvoice endpoint running.");

            if (salesOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order id must be greater than zero."
                });

            _logger.LogInformation("CancelInvoice method called.");

            var result = await _salesInvoicesService.CancelInvoice(salesOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and sales invoice has been cancelled successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Model = "Sales invoice has been cancelled successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the sales invoice hasn't been cancelled.");

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = result.Error
                });
            }
        }

        [HttpGet("CheckInvoiceDueDate/{salesOrderID}")]
        public async Task<IActionResult> CheckInvoiceDueDate([FromRoute] int salesOrderID)
        {
            if (salesOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order id must be greater than zero."
                });

            var result = await _salesInvoicesService.CheckInvoiceDueDate(salesOrderID);

            return result.Succeeded ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                Succeeded = false,
                StatusCode = 400,
                Message = result.Error
            });
        }

        [HttpGet("GetInvoiceBalance/{salesInvoiceID}")]
        public async Task<IActionResult> GetInvoiceBalance([FromRoute] int salesInvoiceID)
        {
            if (salesInvoiceID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Sales order id must be greater than zero."
                });

            var result = await _salesInvoicesService.GetInvoiceBalance(salesInvoiceID);

            return result.Succeeded ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                Succeeded = false,
                StatusCode = 400,
                Message = result.Error
            });
        }

        [HttpGet("GetCustomerOutstandingBalance/{customerID}")]
        public async Task<IActionResult> GetCustomerOutstandingBalance([FromRoute] string customerID)
        {
            if (string.IsNullOrEmpty(customerID))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Customer id must't be empty."
                });

            var result = await _salesInvoicesService.GetCustomerOutstandingBalance(customerID);

            return result.Succeeded ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                Succeeded = false,
                StatusCode = 400,
                Message = result.Error
            });
        }
    }
}
