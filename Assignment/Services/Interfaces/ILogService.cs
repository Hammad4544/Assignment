using Assignment.Models;

namespace Assignment.Services.Interfaces
{
    public interface ILogService
    {
        void Log(BlockLog log);
        IEnumerable<BlockLog> GetLogs(int page, int pageSize);
    }
}
