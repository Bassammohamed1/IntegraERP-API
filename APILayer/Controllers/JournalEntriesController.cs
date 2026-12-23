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
    public class JournalEntriesController(IJournalEntriesService journalEntriesService, ILogger<JournalEntriesController> logger) : ControllerBase
    {
        private readonly IJournalEntriesService _journalEntriesService = journalEntriesService;
        private readonly ILogger<JournalEntriesController> _logger = logger;

        [HttpPost("CreateJournalEntry")]
        public async Task<IActionResult> CreateJournalEntry([FromQuery] int? salesInvoiceID, [FromBody] List<CreateJournalEntryLineDTO> data)
        {
            _logger.LogInformation("CreateJournalEntry endpoint running.");

            if (salesInvoiceID.HasValue)
                if (salesInvoiceID <= 0)
                    return BadRequest(new APIResponse { Succeeded = false, StatusCode = 400, Message = "Sales invoice id must be greater than zero." });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("CreateJournalEntry method called.");

                var result = await _journalEntriesService.CreateJournalEntry(salesInvoiceID, data);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and journal entry created successfully.");

                    return Ok(new APIResponse
                    {
                        StatusCode = 201,
                        Succeeded = true,
                        Model = result.Model
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the journal entry didn't create.");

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

        [HttpPut("PostJournalEntry/{journalEntryID}")]
        public async Task<IActionResult> PostJournalEntry([FromRoute] int journalEntryID)
        {
            _logger.LogInformation("PostJournalEntry endpoint running.");

            if (journalEntryID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Journal entry id must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("PostJournalEntry method called.");

                var result = await _journalEntriesService.PostJournalEntry(journalEntryID);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and journal entry has been posted successfully.");

                    return Ok(new APIResponse
                    {
                        StatusCode = 200,
                        Succeeded = true,
                        Message = "Journal entry has been posted successfully."
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the journal entry didn't post.");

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

        [HttpPut("ReverseJournalEntry/{journalEntryID}")]
        public async Task<IActionResult> ReverseJournalEntry([FromRoute] int journalEntryID)
        {
            _logger.LogInformation("ReverseJournalEntry endpoint running.");

            if (journalEntryID <= 0)
                return BadRequest(new APIResponse
                {
                    Succeeded = false,
                    StatusCode = 400,
                    Message = "Journal entry id must be greater than zero."
                });

            if (ModelState.IsValid)
            {
                _logger.LogInformation("ReverseJournalEntry method called.");

                var result = await _journalEntriesService.ReverseJournalEntry(journalEntryID);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Endpoint ended and journal entry has been reversed successfully.");

                    return Ok(new APIResponse
                    {
                        StatusCode = 200,
                        Succeeded = true,
                        Message = "Journal entry has been reversed successfully."
                    });
                }
                else
                {
                    _logger.LogInformation($"Endpoint ended and the journal entry didn't reverse.");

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