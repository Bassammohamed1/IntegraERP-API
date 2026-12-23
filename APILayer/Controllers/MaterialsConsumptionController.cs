using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin, ProductionManager")]
    [EnableRateLimiting("concurrency")]
    public class MaterialsConsumptionController(IMaterialsConsumptionService materialConsumptionService, ILogger<MaterialsConsumptionController> logger) : ControllerBase
    {
        private readonly IMaterialsConsumptionService _materialConsumptionService = materialConsumptionService;
        private readonly ILogger<MaterialsConsumptionController> _logger = logger;

        [HttpPut("ConsumeMaterials/{productionOrderID}")]
        public async Task<IActionResult> ConsumeMaterials([FromRoute] int productionOrderID)
        {
            _logger.LogInformation("ConsumeMaterials endpoint running.");

            if (productionOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Production order ID must be greater than zero."
                });

            _logger.LogInformation("ConsumeMaterials method called.");

            var result = await _materialConsumptionService.ConsumeMaterials(productionOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and materials have been consumed successfully.");

                return Ok(new APIResponse
                {
                    StatusCode = 200,
                    Succeeded = true,
                    Message = "Materials have been consumed successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the materials haven't been consumed");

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
