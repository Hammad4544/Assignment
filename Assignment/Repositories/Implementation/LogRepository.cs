namespace Assignment.Repositories.Implementation
{
    using Assignment.Models;
    using Assignment.Repositories.InterFaces;
    using System.Collections.Concurrent;

    public class LogRepository : ILogRepository
    {
        private readonly ConcurrentBag<BlockLog> _logs = new();

        public void Add(BlockLog log)
        {
            _logs.Add(log);
        }

        public IEnumerable<BlockLog> GetAll()
        {
            return _logs.OrderByDescending(l => l.Time);
        }
    }
}
