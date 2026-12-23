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
    public class StocksController(IStocksService stocksService, ILogger<StocksController> logger) : ControllerBase
    {
        private readonly IStocksService _stocksService = stocksService;
        private readonly ILogger<StocksController> _logger = logger;

        [HttpGet("Stock/{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _stocksService.GetByID(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No stock exist with id: {id}."
            });
        }

        [HttpGet("Stocks")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _stocksService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("AddStock")]
        public async Task<IActionResult> AddStock([FromBody] CreateStockDTO data)
        {
            if (data is null)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "data can't be empty or null."
                });

            var result = await _stocksService.AddStock(data);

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

        [HttpPost("AddStocks")]
        public async Task<IActionResult> AddStock([FromBody] List<CreateStockDTO> data)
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
                var result = await _stocksService.AddStocks(data);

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

        [HttpPut("UpdateStock/{id:int}")]
        public async Task<IActionResult> UpdateStock([FromRoute] int id, [FromBody] CreateStockDTO data)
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
                var result = await _stocksService.UpdateStock(id, data);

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

        [HttpDelete("DeleteStock/{id:int}")]
        public async Task<IActionResult> DeleteStock([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _stocksService.DeleteStock(id);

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

        [HttpGet("GetProductStock/{productID:int}")]
        public async Task<IActionResult> GetProductStock([FromRoute] int productID)
        {
            if (productID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID must be greater than zero."
                });

            var result = await _stocksService.GetProductStock(productID);

            return result is not null ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result
            }) : BadRequest(new APIResponse
            {
                StatusCode = 400,
                Succeeded = false,
                Message = $"No stock available for product with id: {productID}"
            });
        }

        [HttpGet("GetRawMaterialStock/{rawMaterialID:int}")]
        public async Task<IActionResult> GetRawMaterialStock([FromRoute] int rawMaterialID)
        {
            if (rawMaterialID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Raw material ID must be greater than zero."
                });

            var result = await _stocksService.GetRawMaterialStock(rawMaterialID);

            return result is not null ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result
            }) : BadRequest(new APIResponse
            {
                StatusCode = 400,
                Succeeded = false,
                Message = $"No stock available for raw material with id: {rawMaterialID}"
            });
        }

        [HttpPut("ReserveStock/{productID:int}")]
        public async Task<IActionResult> ReserveStock([FromRoute] int productID, [FromQuery] int quantity)
        {
            _logger.LogInformation("ReserveStock endpoint running.");

            if (productID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID and quantity must be greater than zero."
                });

            _logger.LogInformation("ReserveStock method called.");

            var result = await _stocksService.ReserveStock(productID, quantity);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and stock for product id: {productID} with a quantity of {quantity} has been reserved successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Stock for product id: {productID} with a quantity of {quantity} has been reserved successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the stock for product id: {productID} with a quantity of {quantity} hasn't been reserved.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("ReleaseReservedStock/{productID:int}")]
        public async Task<IActionResult> ReleaseReservedStock([FromRoute] int productID, [FromQuery] int quantity)
        {
            _logger.LogInformation("ReleaseReservedStock endpoint running.");

            if (productID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID and quantity must be greater than zero."
                });

            _logger.LogInformation("ReleaseReservedStock method called.");

            var result = await _stocksService.ReleaseReservedStock(productID, quantity);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and reserved stock for product id: {productID} with a quantity of {quantity} has been released successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Reserved stock for product id: {productID} with a quantity of {quantity} has been released successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the reserved stock for product id: {productID} with a quantity of {quantity} hasn't been released.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("AdjustProductStock/{productID:int}")]
        public async Task<IActionResult> AdjustProductStock([FromRoute] int productID, [FromQuery] int quantity, [FromQuery] bool increase, [FromQuery] string reason)
        {
            _logger.LogInformation("AdjustProductStock endpoint running.");

            if (productID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Product ID and quantity must be greater than zero."
                });

            _logger.LogInformation("AdjustProductStock method called.");

            var result = await _stocksService.AdjustProductStock(productID, quantity, increase, reason);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and stock for product id: {productID} with a quantity of {quantity} has been adjustd successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Stock for product id: {productID} with a quantity of {quantity} has been adjustd successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the stock for product id: {productID} with a quantity of {quantity} hasn't been adjustd.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpPut("AdjustRawMaterialStock/{rawMaterialID:int}")]
        public async Task<IActionResult> AdjustRawMaterialStock([FromRoute] int rawMaterialID, [FromQuery] int quantity, [FromQuery] bool increase, [FromQuery] string reason)
        {
            _logger.LogInformation("AdjustRawMaterialStock endpoint running.");

            if (rawMaterialID <= 0 || quantity <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Raw material ID and quantity must be greater than zero."
                });

            _logger.LogInformation("AdjustRawMaterialStock method called.");

            var result = await _stocksService.AdjustRawMaterialStock(rawMaterialID, quantity, increase, reason);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and stock for raw material id: {rawMaterialID} with a quantity of {quantity} has been adjusted successfully.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Stock for raw material id: {rawMaterialID} with a quantity of {quantity} has been adjusted successfully."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the stock for raw material id: {rawMaterialID} with a quantity of {quantity} hasn't been adjusted.");

                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = result.Error
                });
            }
        }

        [HttpGet("CheckMaterialAvailability/{productionOrderID}")]
        public async Task<IActionResult> CheckMaterialAvailability([FromRoute] int productionOrderID)
        {
            _logger.LogInformation("CheckMaterialAvailability endpoint running.");

            if (productionOrderID <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Production order ID must be greater than zero."
                });

            _logger.LogInformation("CheckMaterialAvailability method called.");

            var result = await _stocksService.CheckMaterialAvailability(productionOrderID);

            if (result.Succeeded)
            {
                _logger.LogInformation($"Endpoint ended and raw materials required for production order id: {productionOrderID} are avaliable.");

                return Ok(new APIResponse
                {
                    Succeeded = true,
                    StatusCode = 200,
                    Message = $"Raw materials required for production order id: {productionOrderID} are avaliable."
                });
            }
            else
            {
                _logger.LogInformation($"Endpoint ended and the raw materials required for production order id: {productionOrderID} aren't avaliable. ");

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