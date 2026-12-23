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
    [EnableRateLimiting("sliding")]
    public class AccountsController(IAccountsService accountsService, ILogger<AccountsController> logger) : ControllerBase
    {
        private readonly IAccountsService _accountsService = accountsService;
        private readonly ILogger<AccountsController> _logger = logger;

        [HttpGet("Account/{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _accountsService.GetByID(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No account exist with id: {id}."
            });
        }

        [HttpGet("Account/{name}")]
        public async Task<IActionResult> GetByName([FromRoute] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Name can't be empty.."
                });

            var result = await _accountsService.GetByName(name);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No account with name {name}."
            });
        }

        [HttpGet("Accounts")]
        public async Task<IActionResult> GetAll([FromQuery] int? page)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _accountsService.GetAll(pageNumber, pageSize);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("AddAccount")]
        public async Task<IActionResult> AddAccount([FromBody] CreateAccountDTO data)
        {
            if (data is null)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "data can't be empty or null."
                });

            if (ModelState.IsValid)
            {
                var result = await _accountsService.AddAccount(data);

                return result.Succeeded ?
                    Ok(new APIResponse
                    {
                        StatusCode = 201,
                        Succeeded = true,
                        Model = result.Model
                    }) :
                    BadRequest(new APIResponse
                    {
                        StatusCode = 400,
                        Succeeded = false,
                        Message = result.Error
                    });
            }

            return BadRequest();
        }

        [HttpPost("AddAccounts")]
        public async Task<IActionResult> AddAccount([FromBody] List<CreateAccountDTO> data)
        {
            if (data is null || !data.Any())
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "data can't be empty or null."
                });

            if (ModelState.IsValid)
            {
                var result = await _accountsService.AddAccounts(data);

                return result.Succeeded ?
                    Ok(new APIResponse
                    {
                        StatusCode = 201,
                        Succeeded = true
                    }) :
                    BadRequest(new APIResponse
                    {
                        StatusCode = 400,
                        Succeeded = false,
                        Message = result.Error
                    });
            }

            return BadRequest();
        }

        [HttpPut("UpdateAccount/{id:int}")]
        public async Task<IActionResult> UpdateAccount([FromRoute] int id, [FromBody] CreateAccountDTO data)
        {
            if (id <= 0 || data is null)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero and data can't be empty or null."
                });

            if (ModelState.IsValid)
            {
                var result = await _accountsService.UpdateAccount(id, data);

                return result.Succeeded ?
                    Ok(new APIResponse
                    {
                        StatusCode = 200,
                        Succeeded = true,
                        Model = result.Model
                    }) :
                    BadRequest(new APIResponse
                    {
                        StatusCode = 400,
                        Succeeded = false,
                        Message = result.Error
                    });
            }

            return BadRequest();
        }

        [HttpDelete("DeleteAccount/{id:int}")]
        public async Task<IActionResult> DeleteAccount([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _accountsService.DeleteAccount(id);

            return result.Succeeded ?
                Ok(new APIResponse
                {
                    StatusCode = 200,
                    Succeeded = true,
                    Model = result.Model
                }) :
                BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
        }

        [HttpGet("AccountBalance/{accountID}")]
        public async Task<IActionResult> AccountBalance([FromRoute] int accountID)
        {
            _logger.LogInformation("AccountBalance endpoint running.");

            if (accountID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Account id must be greater than zero."
                });

            _logger.LogInformation("AccountBalance method called.");

            var result = await _accountsService.AccountBalance(accountID);

            if (result.Succeeded)
            {
                _logger.LogInformation("Endpoint ended and returned account balance successfully.");

                return Ok(new APIResponse
                {
                    StatusCode = 200,
                    Succeeded = true,
                    Model = result.Model
                });
            }
            else
            {
                _logger.LogInformation("Endpoint ended and didn't return account balance.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpGet("TrialBalance")]
        public async Task<IActionResult> TrialBalance()
        {
            _logger.LogInformation("TrialBalance endpoint running.");

            _logger.LogInformation("TrialBalance method called.");

            var result = await _accountsService.TrialBalance();

            _logger.LogInformation("Endpoint ended and returned trial balance successfully.");

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result.Model
            });
        }
    }
}