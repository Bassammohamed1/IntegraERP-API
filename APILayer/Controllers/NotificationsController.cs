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
    [Authorize(Roles = "Admin")]
    [EnableRateLimiting("sliding")]
    public class NotificationsController(INotificationsService notificationsService) : ControllerBase
    {
        private readonly INotificationsService _notificationsService = notificationsService;

        [HttpGet("Notifications")]
        public async Task<IActionResult> GetAll([FromQuery] int? page, [FromBody] List<Filter>? filters, [FromQuery] string? sortBy, [FromQuery] string? sortDirection)
        {
            int pageNumber = 0;
            int pageSize = 0;

            if (page > 0)
            {
                pageNumber = page ?? 1;
                pageSize = 10;
            }

            var result = await _notificationsService.GetAll(pageNumber, pageSize, filters ?? new List<Filter>(), sortBy, sortDirection);

            return Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            });
        }

        [HttpPost("CreateNotification")]
        public async Task<IActionResult> CreateNotification([FromQuery] int? rawMaterialID, [FromQuery] int? productID, [FromQuery] int notificationType)
        {
            if (rawMaterialID.HasValue)
                if (rawMaterialID <= 0 || notificationType <= 0)
                    return BadRequest(new APIResponse
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Message = "Raw material id and notification type must be greater than zero."
                    });

            if (productID.HasValue)
                if (productID <= 0 || notificationType <= 0)
                    return BadRequest(new APIResponse
                    {
                        Succeeded = false,
                        StatusCode = 400,
                        Message = "Product id and notification type must be greater than zero."
                    });

            var result = await _notificationsService.CreateNotification(rawMaterialID, productID, notificationType);

            return result.Succeeded ? Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 201,
                Model = result.Model
            }) : BadRequest(new APIResponse
            {
                Succeeded = false,
                StatusCode = 400,
                Message = result.Error
            });
        }

        [HttpGet("GetNotification/{id}")]
        public async Task<IActionResult> GetNotification([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Notification id must be greater than zero."
                });

            var result = await _notificationsService.GetNotification(id);

            return result is not null ? Ok(new APIResponse
            {
                StatusCode = 200,
                Succeeded = true,
                Model = result
            }) : NotFound(new APIResponse
            {
                StatusCode = 404,
                Succeeded = false,
                Message = $"No notification exist with id: {id}."
            });
        }

        [HttpGet("GetNotifications")]
        public async Task<IActionResult> GetNotifications()
        {
            var result = await _notificationsService.GetNotifications();

            return Ok(new APIResponse
            {
                Succeeded = true,
                StatusCode = 200,
                Model = result.Model
            });
        }

        [HttpPut("MarkNotificationAsRead/{id}")]
        public async Task<IActionResult> MarkNotificationAsRead([FromRoute] int id)
        {
            if (id <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Notification id must be greater than zero."
                });

            var result = await _notificationsService.MarkNotificationAsRead(id);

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

        [HttpPut("MarkUnreadedNotificationsAsRead")]
        public async Task<IActionResult> MarkUnreadedNotificationsAsRead()
        {
            var result = await _notificationsService.MarkUnreadedNotificationsAsRead();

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
