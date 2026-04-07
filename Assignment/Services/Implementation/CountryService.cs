using Assignment.Models;
using Assignment.Repositories.Implementation;
using Assignment.Repositories.InterFaces;
using Assignment.Services.Interfaces;

namespace Assignment.Services.Implementation
{
    public class CountryService : ICountryService
    {
        private readonly ICountryRepo _repo;

        public CountryService(ICountryRepo repo)
        {
            _repo = repo;
        }

        public bool BlockCountry(string code)
        {
            return _repo.Add(code);
        }

        public bool UnblockCountry(string code)
        {
            return _repo.Remove(code);
        }

        public IEnumerable<BlockedCountry> GetAll(string? search, int page, int pageSize)
        {
            var data = _repo.GetAll();

            if (!string.IsNullOrEmpty(search))
            {
                data = data.Where(c => c.Code.Contains(search.ToUpper()));
            }

            return data
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }
    }
}
