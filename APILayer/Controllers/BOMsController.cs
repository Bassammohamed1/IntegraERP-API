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
    [Authorize(Roles = "Admin, ProductionManager")]
    [EnableRateLimiting("sliding")]
    public class BOMsController(IBOMsService billOfMaterialsService) : ControllerBase
    {
        private readonly IBOMsService _billOfMaterialsService = billOfMaterialsService;

        [HttpGet("BillOfMaterial/{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _billOfMaterialsService.GetByID(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No bill of material exist with id: {id}."
            });
        }

        [HttpGet("BillOfMaterials")]
        public async Task<IActionResult> GetAll([FromQuery] int? page)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _billOfMaterialsService.GetAll(pageNumber, pageSize);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("AddBillOfMaterial")]
        public async Task<IActionResult> AddBillOfMaterial([FromBody] CreateBillOfMaterialDTO data)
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
                var result = await _billOfMaterialsService.AddBillOfMaterial(data);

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

        [HttpPost("AddBillOfMaterials")]
        public async Task<IActionResult> AddBillOfMaterial([FromBody] List<CreateBillOfMaterialDTO> data)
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
                var result = await _billOfMaterialsService.AddBillOfMaterials(data);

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

        [HttpPut("UpdateBillOfMaterial/{id:int}")]
        public async Task<IActionResult> UpdateBillOfMaterial([FromRoute] int id, [FromBody] CreateBillOfMaterialDTO data)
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
                var result = await _billOfMaterialsService.UpdateBillOfMaterial(id, data);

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

        [HttpDelete("DeleteBillOfMaterial/{id:int}")]
        public async Task<IActionResult> DeleteBillOfMaterial([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _billOfMaterialsService.DeleteBillOfMaterial(id);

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
