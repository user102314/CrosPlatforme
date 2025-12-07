using System.Text.Json;
using NumberGuesserPlus.Core.Entities;
using NumberGuesserPlus.Core.Services;

namespace NumberGuesserPlus.Infrastructure.Repo
{
    public class GameRepository : IGameRepository
    {

        private readonly string _filePath;
#if DEBUG
        public string FilePath => _filePath;
#endif
        public GameRepository(RepoConfig config)
        {
            _filePath = Path.Combine(config.Path, "guesser_save.json");
        }

        public async Task SaveGameAsync(GameInfo game)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(game, options);
            await File.WriteAllTextAsync(_filePath, json);
        }

        public async Task<GameInfo?> LoadGameAsync()
        {
            if (!File.Exists(_filePath))
                return null;

            try
            {
                var json = await File.ReadAllTextAsync(_filePath);
                return JsonSerializer.Deserialize<GameInfo>(json);
            }
            catch
            {
                return null;
            }
        }

        public Task<bool> GameSaveExistsAsync()
        {
            return Task.FromResult(File.Exists(_filePath));
        }
    }
}
