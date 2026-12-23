using ApplicationLayer.Helpers;
using ApplicationLayer.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace APILayer.Controllers
{
    [Route("")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("sliding")]
    public class RolesController(IRolesService rolesService, ILogger<RolesController> logger) : ControllerBase
    {
        private readonly IRolesService _rolesService = rolesService;
        private readonly ILogger<RolesController> _logger = logger;

        [HttpGet("Roles")]
        public async Task<IActionResult> GetRoles()
        {
            var result = _rolesService.GetRoles();

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });

        }

        [HttpPost("CreateRole")]
        public async Task<IActionResult> CreateRole([FromQuery] string roleName)
        {
            _logger.LogInformation("CreateRole endpoint running.");

            if (string.IsNullOrEmpty(roleName))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Role name can't be empty."
                });

            _logger.LogInformation("CreateRole method called.");

            var result = await _rolesService.CreateRole(roleName);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and role: {roleName} has been created successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 201,
                    Message = $"Role: {roleName} has been created successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the role: {roleName} hasn't been created");

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = result.Error
                });
            }
        }
    }
}
