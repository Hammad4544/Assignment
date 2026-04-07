namespace Assignment.Services.Implementation
{
    using Assignment.Dtos;
    using Assignment.Models;
    using Assignment.Services.Interfaces;
    using System.Net.Http.Json;

    public class IpService : IIpService
    {
        private readonly HttpClient _httpClient;

        public IpService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IpResponseDto?> Lookup(string? ip, HttpContext context)
        {
            if (string.IsNullOrEmpty(ip))
            {
                ip = context.Connection.RemoteIpAddress?.ToString();
            }

            if (string.IsNullOrEmpty(ip))
                return null;

            var url = $"https://ipapi.co/{ip}/json/";

            var response = await _httpClient.GetAsync(url);

            //Console.WriteLine(response.StatusCode);

            if (!response.IsSuccessStatusCode)
                return null;

            var data = await response.Content.ReadFromJsonAsync<IpApiResponse>();

            return new IpResponseDto
            {
                Country = data.country_name,
                CountryCode = data.country_code,
                Org = data.org
            };
        }
    }
}
