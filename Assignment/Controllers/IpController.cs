using Assignment.Models;
using Assignment.Repositories.Implementation;
using Assignment.Repositories.InterFaces;
using Assignment.Services.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Assignment.Controllers
{
    [ApiController]
    [Route("api/ip")]
    public class IpController : ControllerBase
    {
        private readonly IIpService _ipService;

        public IpController(IIpService ipService)
        {
            _ipService = ipService;
        }

        [HttpGet("lookup")]
        public async Task<IActionResult> Lookup(string? ipAddress)
        {
            var result = await _ipService.Lookup(ipAddress, HttpContext);

            if (result == null)
                return BadRequest("Invalid IP or API error");

            return Ok(result);
        }

        [HttpGet("check-block")]
        public async Task<IActionResult> CheckBlock(
    [FromServices] ICountryRepo countryRepo,
    [FromServices] ILogService logService)
        {
            var ip = HttpContext.Connection.RemoteIpAddress?.ToString();

            var ipData = await _ipService.Lookup(ip, HttpContext);

            if (ipData == null)
                return BadRequest("Error fetching IP data");

            var isBlocked = countryRepo.Exists(ipData.CountryCode);

            
            var log = new BlockLog
            {
                Ip = ip!,
                CountryCode = ipData.CountryCode,
                IsBlocked = isBlocked,
                Time = DateTime.UtcNow,
                UserAgent = Request.Headers["User-Agent"].ToString()
            };

            logService.Log(log);

            return Ok(new
            {
                ip,
                ipData.Country,
                ipData.CountryCode,
                isBlocked
            });
        }
    }
}
