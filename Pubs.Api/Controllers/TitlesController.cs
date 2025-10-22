using Microsoft.AspNetCore.Mvc;
using Pubs.Api.DTOs;
using Pubs.API.Interfaces;

namespace Pubs.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TitlesController(ITitleService titleService) : ControllerBase
    {
        private readonly ITitleService _titleService = titleService;

        [HttpGet]
        public async Task<ActionResult<IEnumerable<TitleDto>>> GetTitles()
        {
            var titles = await _titleService.GetAllTitlesAsync();
            return Ok(titles);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TitleDto>> GetTitle(string id)
        {
            try
            {
                var title = await _titleService.GetTitleByIdAsync(id);
                return Ok(title);
            }
            catch (ArgumentException ex)
            {
                return NotFound(ex.Message);
            }
        }

        [HttpPost]
        public async Task<ActionResult<TitleDto>> CreateTitle([FromBody] CreateTitleDto titleDto)
        {
            try
            {
                var createdTitle = await _titleService.CreateTitleAsync(titleDto);
                return CreatedAtAction(nameof(GetTitle), new { id = createdTitle.TitleId }, createdTitle);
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
        public async Task<IActionResult> UpdateTitle(string id, [FromBody] CreateTitleDto titleDto)
        {
            try
            {
                await _titleService.UpdateTitleAsync(id, titleDto);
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
        public async Task<IActionResult> DeleteTitle(string id)
        {
            try
            {
                await _titleService.DeleteTitleAsync(id);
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