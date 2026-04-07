using Assignment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [ApiController]
    [Route("api/countries")]
    public class CountriesController : ControllerBase
    {
        private readonly ICountryService _service;

        public CountriesController(ICountryService service)
        {
            _service = service;
        }

        [HttpPost("block")]
        public IActionResult Block(string code)
        {
            if (!_service.BlockCountry(code))
                return Conflict("Country already blocked");

            return Ok();
        }

        [HttpDelete("block/{code}")]
        public IActionResult Unblock(string code)
        {
            if (!_service.UnblockCountry(code))
                return NotFound();

            return Ok();
        }

        [HttpGet("blocked")]
        public IActionResult GetAll(string? search, int page = 1, int pageSize = 10)
        {
            var result = _service.GetAll(search, page, pageSize);
            return Ok(result);
        }

        [HttpPost("temporal-block")]
        public IActionResult TempBlock(
    [FromServices] ITempBlockService tempService,
    string code,
    int durationMinutes)
        {
            var result = tempService.TempBlock(code, durationMinutes);

            if (!result)
                return BadRequest("Invalid data or already blocked");

            return Ok();
        }
    }
}
