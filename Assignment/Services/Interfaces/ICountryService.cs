using Assignment.Models;

namespace Assignment.Services.Interfaces
{
    public interface ICountryService
    {
        bool BlockCountry(string code);
        bool UnblockCountry(string code);
        IEnumerable<BlockedCountry> GetAll(string? search, int page, int pageSize);

    }
}
