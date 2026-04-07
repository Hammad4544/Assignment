using Assignment.Models;

namespace Assignment.Repositories.InterFaces
{
    public interface ICountryRepo
    {
        bool Add(string code, DateTime? expireAt = null);
        bool Remove(string code);
        IEnumerable<BlockedCountry> GetAll();
        bool Exists(string code);

        public IEnumerable<BlockedCountry> GetExpired();
        public void RemoveExpired();



    }
}
