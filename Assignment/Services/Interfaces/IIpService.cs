using Assignment.Dtos;

namespace Assignment.Services.Interfaces
{
    public interface IIpService
    {
        Task<IpResponseDto?> Lookup(string? ip, HttpContext context);
    }
}
