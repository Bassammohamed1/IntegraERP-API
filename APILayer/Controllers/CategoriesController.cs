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
    public class CategoriesController(ICategoriesService categoriesService) : ControllerBase
    {
        private readonly ICategoriesService _categoriesService = categoriesService;

        [HttpGet("Category/{id:int}")]
        public async Task<IActionResult> GetByID([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _categoriesService.GetByID(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No category exist with id: {id}."
            });
        }

        [HttpGet("Category/{name}")]
        public async Task<IActionResult> GetByName([FromRoute] string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "Name can't be empty."
                });

            var result = await _categoriesService.GetByName(name);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No category exist with name: {name}."
            });
        }

        [HttpGet("Categories")]
        public async Task<IActionResult> GetAll([FromQuery] int? page)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _categoriesService.GetAll(pageNumber, pageSize);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("AddCategory")]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryDTO data)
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
                var result = await _categoriesService.AddCategory(data);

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

        [HttpPost("AddCategorys")]
        public async Task<IActionResult> AddCategory([FromBody] List<CreateCategoryDTO> data)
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
                var result = await _categoriesService.AddCategories(data);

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

        [HttpPut("UpdateCategory/{id:int}")]
        public async Task<IActionResult> UpdateCategory([FromRoute] int id, [FromBody] CreateCategoryDTO data)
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
                var result = await _categoriesService.UpdateCategory(id, data);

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

        [HttpDelete("DeleteCategory/{id:int}")]
        public async Task<IActionResult> DeleteCategory([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    StatusCode = 400,
                    Succeeded = false,
                    Message = "ID must be greater than zero."
                });

            var result = await _categoriesService.DeleteCategory(id);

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