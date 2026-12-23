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
    public class UsersController(IUsersService usersService, ILogger<UsersController> logger) : ControllerBase
    {
        private readonly IUsersService _usersService = usersService;
        private readonly ILogger<UsersController> _logger = logger;

        [HttpGet("User/{id:int}")]
        public async Task<IActionResult> GetUserByID([FromRoute] string userID)
        {
            if (string.IsNullOrEmpty(userID))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "User id must be greater than zero."
                });

            var result = await _usersService.GetByID(userID);

            return result is not null ? Ok(new APIResponse { Succeeded = true, Model = result })
                : NotFound(new APIResponse { Succeeded = false, StatusCode = 404, Message = $"No user exist with id: {userID}" });
        }

        [HttpGet("User/{userName}")]
        public async Task<IActionResult> GetUserByName([FromRoute] string userName)
        {
            if (string.IsNullOrEmpty(userName))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "User name must be greater than zero."
                });

            var result = await _usersService.GetByName(userName);

            return result is not null ? Ok(new APIResponse { Succeeded = true, Model = result })
                : NotFound(new APIResponse { Succeeded = false, StatusCode = 404, Message = $"No user exist with name: {userName}" });
        }

        [HttpGet("Users")]
        public async Task<IActionResult> GetUsers()
        {
            var result = _usersService.GetAll();

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });

        }

        [HttpPost("AddToRole/{userID}")]
        public async Task<IActionResult> AddToRole([FromRoute] string userID, [FromQuery] string roleName)
        {
            _logger.LogInformation("AddToRole endpoint running.");

            if (string.IsNullOrEmpty(userID) || string.IsNullOrEmpty(roleName))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "User ID and role name can't be empty."
                });

            _logger.LogInformation("AddToRole method called.");

            var result = await _usersService.AddToRole(userID, roleName);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and user with id: {userID} has been added to role: {roleName} successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"User with id: {userID} has been added to role: {roleName} successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the user with id: {userID} hasn't been added to role: {roleName}.");

                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = result.Error
                });
            }
        }

        [HttpPost("RemoveFromRole/{userID}")]
        public async Task<IActionResult> RemoveFromRole([FromRoute] string userID, [FromQuery] string roleName)
        {
            _logger.LogInformation("RemoveFromRole endpoint running.");

            if (string.IsNullOrEmpty(roleName))
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "User ID and role name can't be empty."
                });

            _logger.LogInformation("RemoveFromRole method called.");

            var result = await _usersService.RemoveFromRole(userID, roleName);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and user: {userID} has been removed from role: {roleName} successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"User: {userID} has been removed from role: {roleName} successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and user: {userID} hasn't been removed from role: {roleName}.");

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
