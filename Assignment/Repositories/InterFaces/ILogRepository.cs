using Assignment.Models;

namespace Assignment.Repositories.InterFaces
{
    public interface ILogRepository
    {
        void Add(BlockLog log);
        IEnumerable<BlockLog> GetAll();
    }
}
