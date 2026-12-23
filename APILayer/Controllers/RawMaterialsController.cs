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
    [EnableRateLimiting("sliding")]
    public class RawMaterialsController(IRawMaterialsService rawMaterialsService) : ControllerBase
    {
        private readonly IRawMaterialsService _rawMaterialsService = rawMaterialsService;

        [HttpGet("RawMaterial/{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _rawMaterialsService.GetByID(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No raw material exist with id: {id}."
            });
        }

        [HttpGet("RawMaterial/{name}")]
        public async Task<IActionResult> GetByName([FromRoute] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Name can't be empty."
                });

            var result = await _rawMaterialsService.GetByName(name);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No raw material exist with name: {name}."
            });
        }

        [HttpGet("RawMaterials")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = page ?? 1;
            int pageSize = 9;

            var result = await _rawMaterialsService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("AddRawMaterial")]
        public async Task<IActionResult> AddRawMaterial([FromBody] CreateRawMaterialDTO data)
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
                var result = await _rawMaterialsService.AddRawMaterial(data);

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

        [HttpPost("AddRawMaterials")]
        public async Task<IActionResult> AddRawMaterial([FromBody] List<CreateRawMaterialDTO> data)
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
                var result = await _rawMaterialsService.AddRawMaterials(data);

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

        [HttpPut("UpdateRawMaterial/{id:int}")]
        public async Task<IActionResult> UpdateRawMaterial([FromRoute] int id, [FromBody] CreateRawMaterialDTO data)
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
                var result = await _rawMaterialsService.UpdateRawMaterial(id, data);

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

        [HttpDelete("DeleteRawMaterial/{id:int}")]
        public async Task<IActionResult> DeleteRawMaterial([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _rawMaterialsService.DeleteRawMaterial(id);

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
    }
}
