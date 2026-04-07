namespace Assignment.Services.Interfaces
{
    public interface ITempBlockService
    {
        bool TempBlock(string code, int durationMinutes);
    }
}
