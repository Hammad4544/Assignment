using Assignment.Models;
using Assignment.Repositories.InterFaces;
using Assignment.Services.Interfaces;

namespace Assignment.Services.Implementation
{
    public class LogService : ILogService
    {
        private readonly ILogRepository _repo;

        public LogService(ILogRepository repo)
        {
            _repo = repo;
        }

        public void Log(BlockLog log)
        {
            _repo.Add(log);
        }

        public IEnumerable<BlockLog> GetLogs(int page, int pageSize)
        {
            return _repo.GetAll()
                .Skip((page - 1) * pageSize)
                .Take(pageSize);
        }
    }
}
