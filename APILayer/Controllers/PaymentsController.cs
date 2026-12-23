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
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("concurrency")]
    public class PaymentsController(IPaymentsService paymentsService, ILogger<PaymentsController> logger) : ControllerBase
    {
        private readonly IPaymentsService _paymentsService = paymentsService;
        private readonly ILogger<PaymentsController> _logger = logger;

        [HttpPost("RecordPayment")]
        public async Task<IActionResult> RecordPayment(CreatePaymentDTO data)
        {
            _logger.LogInformation("RecordPayment endpoint running.");

            if (data.IsPurchaseTransfer && data.SupplierID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Supplier ID must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("RecordPayment method called");

                var result = await _paymentsService.RecordPayment(data);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and the payment has been recorded successfully.");

                    return Ok(new APIResponse
                    {
                        Succeeded = true,
                        StatusCode = 201,
                        Message = "Payment has been recorded successfully."
                    });
                }
                else
                {
                    _logger.LogInformation("Endpoint ended and the payment hasn't been recorded.");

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
    }
}
