using Assignment.Repositories.Implementation;
using Assignment.Repositories.InterFaces;
using Assignment.Services.Interfaces;

namespace Assignment.Services.Implementation
{
    public class TempBlockService : ITempBlockService
    {
        private readonly ICountryRepo _repo;

        public TempBlockService(ICountryRepo repo)
        {
            _repo = repo;
        }

        public bool TempBlock(string code, int durationMinutes)
        {
            if (durationMinutes < 1 || durationMinutes > 1440)
                return false;

            var expireAt = DateTime.UtcNow.AddMinutes(durationMinutes);

            return _repo.Add(code, expireAt);
        }
    }
}
