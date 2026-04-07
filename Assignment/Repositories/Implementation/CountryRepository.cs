namespace Assignment.Repositories.Implementation
{
    using Assignment.Models;
    using Assignment.Repositories.InterFaces;
    using System.Collections.Concurrent;

    public class CountryRepository : ICountryRepo
    {
        private readonly ConcurrentDictionary<string, BlockedCountry> _countries = new();

        public bool Add(string code, DateTime? expireAt = null)
        {
            return _countries.TryAdd(code.ToUpper(), new BlockedCountry
            {
                Code = code.ToUpper(),
                ExpireAt = expireAt
            });
        }

        public bool Remove(string code)
        {
            return _countries.TryRemove(code.ToUpper(), out _);
        }

        public IEnumerable<BlockedCountry> GetAll()
        {
            return _countries.Values;
        }

        public bool Exists(string code)
        {
            return _countries.ContainsKey(code.ToUpper());
        }

        public IEnumerable<BlockedCountry> GetExpired()
        {
            return _countries.Values
                             .Where(c => c.ExpireAt != null && c.ExpireAt <= DateTime.UtcNow);

        }

        public void RemoveExpired()
        {

            var expired = GetExpired();

            foreach (var c in expired)
            {
                _countries.TryRemove(c.Code, out _);
            }

        }
    }
}
