// Controllers/PublishersController.cs
using Microsoft.AspNetCore.Mvc;
using Pubs.Api.DTOs;
using Pubs.API.Interfaces;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PublishersController(IPublisherService publisherService) : ControllerBase
    {
        private readonly IPublisherService _publisherService = publisherService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<PublisherDto>>> GetPublishers()
        {
            var publishers = await _publisherService.GetAllPublishersAsync();
            return Ok(publishers);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<PublisherDto>> GetPublisher(string id)
        {
            try
            {
                var publisher = await _publisherService.GetPublisherByIdAsync(id);
                return Ok(publisher);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpGet("{id}/titles")]
        public async Task<ActionResult<IEnumerable<TitleDto>>> GetPublisherTitles(string id)
        {
            try
            {
                var titles = await _publisherService.GetPublisherTitlesAsync(id);
                return Ok(titles);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<PublisherDto>> CreatePublisher([FromBody] CreatePublisherDto publisherDto)
        {
            try
            {
                var createdPublisher = await _publisherService.CreatePublisherAsync(publisherDto);
                return CreatedAtAction(nameof(GetPublisher), new { id = createdPublisher.PubId }, createdPublisher);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdatePublisher(string id, [FromBody] UpdatePublisherDto publisherDto)
        {
            try
            {
                await _publisherService.UpdatePublisherAsync(id, publisherDto);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePublisher(string id)
        {
            try
            {
                await _publisherService.DeletePublisherAsync(id);
                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Erro interno: {ex.Message}");
            }
        }
    }
}