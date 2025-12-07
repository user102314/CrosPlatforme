using NumberGuesserPlus.Core.Entities;

namespace NumberGuesserPlus.Core.Services
{
    public interface IGameRepository
    {
        Task SaveGameAsync(GameInfo game);
        Task<GameInfo?> LoadGameAsync();
        Task<bool> GameSaveExistsAsync();
    }
}
